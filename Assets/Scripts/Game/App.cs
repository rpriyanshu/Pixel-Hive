using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>
    /// Entry point, on the "App" object in the Main scene. Holds the data assets and canvas references, keeps
    /// the stage fitted to the screen and switches between the menu and gameplay screens.
    ///
    /// Responsive strategy: every screen is laid out once on a fixed 1080x1920 stage. The stage is scaled
    /// uniformly to the largest size that fits inside the safe area and centred in it, so the game looks the
    /// same on every phone, tablet and resolution. Leftover space (tall phones, tablets, notches) is filled
    /// by the full-screen backdrop scenery instead of black bars.
    /// </summary>
    public sealed class App : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private ArtLibrary _art;
        [SerializeField] private AudioLibrary _audio;
        [SerializeField] private GameConfig _config;
        [SerializeField] private PrefabLibrary _prefabs;

        [Header("Scene")]
        [SerializeField] private CanvasScaler _scaler;
        [Tooltip("Full-screen layer behind the safe area for scenery (fills tablets / notches edge to edge).")]
        [SerializeField] private RectTransform _backdrop;
        [Tooltip("Fixed-size stage (the scaler's reference resolution) that holds all gameplay and UI. It is scaled\n" +
                 "uniformly to fit the device safe area, so the game keeps one aspect ratio on every screen.")]
        [SerializeField] private RectTransform _safe;

        private GameObject _current;
        private int _lastW, _lastH;
        private Rect _lastSafe;
        private bool _inMenu;

        public RectTransform Backdrop => _backdrop;

        private void Awake()
        {
            Art.Init(_art);
            GameConfig.Current = _config;
            PrefabLibrary.Current = _prefabs;

            // Smooth, battery-friendly pacing: 60 fps target with vSync off (required for targetFrameRate on Android).
            QualitySettings.vSyncCount = 0;
            Perf.Init();             // 60 fps target + Lite mode on older devices
            Haptics.EnsurePermission();
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Sfx.Init(this, _audio);

            // Nothing is audible without an AudioListener (the Main scene's camera has one).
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

        /// <summary>One finger at a time: a second finger can't press another crate or button mid-tap.</summary>
        private static void SingleTouch()
        {
#if ENABLE_INPUT_SYSTEM
            var module = FindAnyObjectByType<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            if (module != null) module.pointerBehavior = UnityEngine.InputSystem.UI.UIPointerBehavior.SingleUnifiedPointer;
#else
            Input.multiTouchEnabled = false;
#endif
        }

        /// <summary>
        /// Responds to resolution / safe-area changes at runtime (foldables, split-screen, the editor Game view).
        /// The stage keeps its size and contents, so only its scale and the scenery behind it change.
        /// </summary>
        private void Update()
        {
            Perf.Tick(Time.unscaledDeltaTime);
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

            // "Expand" keeps the whole reference resolution visible on any aspect ratio.
            _scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            _scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            // Apply the same factor right away (the scaler itself only updates on its next Update), so the
            // stage is fitted against the final canvas size this frame.
            var reference = _scaler.referenceResolution;
            float factor = Mathf.Min(Screen.width / reference.x, Screen.height / reference.y);
            _scaler.GetComponent<Canvas>().scaleFactor = factor;
            FitStage(factor);
            Canvas.ForceUpdateCanvases();
        }

        /// <summary>Scales the fixed-size stage uniformly into the safe area and centres it there.</summary>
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

        internal void ClearBackdrop()
        {
            for (int i = Backdrop.childCount - 1; i >= 0; i--) Destroy(Backdrop.GetChild(i).gameObject);
        }

        /// <summary>Converts a height measured from the bottom of the stage into backdrop units (from its bottom).</summary>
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
            Swap(MenuScreen.Create(this, _safe).gameObject);
        }

        public void StartLevel(int id)
        {
            Progress.CurrentLevel = id;
            Swap(null);
            ClearBackdrop();
            _inMenu = false;
            Swap(GameController.Create(this, _safe, id).gameObject);
        }
    }
}
