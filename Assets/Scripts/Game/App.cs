using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>
    /// Entry point and composition root (the "App" object in the Main scene). Builds the services from the
    /// data assets, keeps the stage fitted to the screen and switches between the menu and game screens.
    ///
    /// Every screen is laid out once on a fixed 1080x1920 stage, scaled uniformly into the safe area and
    /// centred there, so the game looks the same on any resolution. The backdrop scenery fills the rest.
    /// </summary>
    public sealed class App : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private ArtLibrary _art;
        [SerializeField] private AudioLibrary _audio;
        [SerializeField] private GameConfig _config;
        [SerializeField] private PrefabLibrary _prefabs;
        [SerializeField] private LevelCatalog _levels;

        [Header("Scene")]
        [SerializeField] private CanvasScaler _scaler;
        [Tooltip("Full-screen layer behind the stage for scenery.")]
        [SerializeField] private RectTransform _backdrop;
        [Tooltip("Fixed-size stage (the scaler's reference resolution) that holds every screen.")]
        [SerializeField] private RectTransform _safe;

        private GameServices _services;
        private GameObject _current;
        private int _lastW, _lastH;
        private Rect _lastSafe;
        private bool _inMenu;

        public RectTransform Backdrop => _backdrop;

        private void Awake()
        {
            // vSync off so targetFrameRate (60, set by QualityMonitor) applies on Android.
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            var quality = new QualityMonitor();
            var haptics = new Haptics();
            var audio = new AudioPlayer(gameObject, _audio);
            var progress = new PlayerProgress(_config, _levels.Count);
            _services = new GameServices(_config, _art, _prefabs, _levels, audio, haptics, quality, progress);

            // Nothing is audible without an AudioListener (the Main scene camera has one).
            if (FindAnyObjectByType<AudioListener>() == null)
            {
                var host = Camera.main != null ? Camera.main.gameObject : gameObject;
                host.AddComponent<AudioListener>();
            }
            AudioListener.volume = 1f;

            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
                es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                es.AddComponent<StandaloneInputModule>();
#endif
            }
            SingleTouch();

            ApplyScreen();
        }

        private void Start() => ShowMenu();

        /// <summary>One finger at a time, so a second finger can't press another crate mid-tap.</summary>
        private static void SingleTouch()
        {
#if ENABLE_INPUT_SYSTEM
            var module = FindAnyObjectByType<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            if (module != null) module.pointerBehavior = UnityEngine.InputSystem.UI.UIPointerBehavior.SingleUnifiedPointer;
#else
            Input.multiTouchEnabled = false;
#endif
        }

        /// <summary>Resolution / safe-area changes at runtime (foldables, split screen, the editor Game view).</summary>
        private void Update()
        {
            _services.Quality.Tick(Time.unscaledDeltaTime);
            if (Screen.width == _lastW && Screen.height == _lastH && Screen.safeArea == _lastSafe) return;
            ApplyScreen();
            if (_inMenu) ShowMenu();
            else if (_current && _current.TryGetComponent(out GameController game)) game.OnScreenChanged();
        }

        private void ApplyScreen()
        {
            _lastW = Screen.width;
            _lastH = Screen.height;
            _lastSafe = Screen.safeArea;

            // "Expand" keeps the whole reference resolution visible on any aspect ratio. The scaler only applies
            // its factor on its next Update, so set it now and fit the stage against the final canvas size.
            _scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            _scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var reference = _scaler.referenceResolution;
            float factor = Mathf.Min(Screen.width / reference.x, Screen.height / reference.y);
            _scaler.GetComponent<Canvas>().scaleFactor = factor;
            FitStage(factor);
            Canvas.ForceUpdateCanvases();
        }

        private void FitStage(float canvasScale)
        {
            // Safe area in canvas units (the stage's parent is the full-screen canvas).
            var sa = Screen.safeArea;
            var safeSize = sa.size / canvasScale;
            var safeCentre = sa.center / canvasScale;

            var stage = _scaler.referenceResolution;
            float scale = Mathf.Min(safeSize.x / stage.x, safeSize.y / stage.y);

            _safe.anchorMin = _safe.anchorMax = Vector2.zero;
            _safe.pivot = new Vector2(0.5f, 0.5f);
            _safe.sizeDelta = stage;
            _safe.anchoredPosition = safeCentre;
            _safe.localScale = new Vector3(scale, scale, 1f);
        }

        private void Swap(GameObject next)
        {
            if (_current) Destroy(_current);
            _current = next;
        }

        private void ClearBackdrop()
        {
            for (int i = Backdrop.childCount - 1; i >= 0; i--) Destroy(Backdrop.GetChild(i).gameObject);
        }

        /// <summary>Converts a height above the bottom of the stage into backdrop units above the backdrop's bottom.</summary>
        public float BackdropY(float safeY)
        {
            var world = _safe.TransformPoint(new Vector3(0, _safe.rect.yMin + safeY, 0));
            return Backdrop.InverseTransformPoint(world).y - Backdrop.rect.yMin;
        }

        public void ShowMenu()
        {
            Swap(null);
            ClearBackdrop();
            _inMenu = true;
            var menu = Instantiate(_prefabs.menuScreen, _safe, false);
            Swap(menu.gameObject);
            menu.Init(this, _services);
        }

        public void StartLevel(int id)
        {
            _services.Progress.CurrentLevel = id;
            Swap(null);
            ClearBackdrop();
            _inMenu = false;
            var game = Instantiate(_prefabs.gameScreen, _safe, false);
            Swap(game.gameObject);
            game.Init(this, _services, id);
        }
    }
}
