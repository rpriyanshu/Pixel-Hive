using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>Title screen: bobbing logo, bees circling the hive, play / levels / gallery / settings.</summary>
    public sealed class MenuScreen : MonoBehaviour
    {
        [SerializeField] private RectTransform _logo;
        [SerializeField] private RectTransform _hive;
        [SerializeField] private RectTransform[] _bees;
        [SerializeField] private JuicyButton _play;
        [SerializeField] private JuicyButton _levels;
        [SerializeField] private JuicyButton _gallery;
        [SerializeField] private JuicyButton _settings;
        [SerializeField] private RectTransform _popupLayer;

        private PlayerProgress _progress;
        private float _t;

        public void Init(App app, GameServices services)
        {
            _progress = services.Progress;
            var scenery = Instantiate(services.Prefabs.menuScenery, app.Backdrop, false);
            scenery.Init(services.Quality);
            scenery.FitDirtTiling();

            var popups = new PopupLayer(_popupLayer, services);
            _play.OnClick = () => app.StartLevel(_progress.CurrentLevel);
            _levels.OnClick = () => popups.LevelSelect(app.StartLevel);
            _gallery.OnClick = popups.Gallery;
            _settings.OnClick = () => popups.Settings(RefreshPlayLabel);
            Ui.BindButtons(this, services.Feedback);
            RefreshPlayLabel();

            Tween.PopIn(_hive, 0.6f);
            Tween.PopIn(_play.transform, 0.5f);
        }

        private void RefreshPlayLabel() => _play.Label.text = $"Level {_progress.CurrentLevel}";

        private void Update()
        {
            _t += Time.deltaTime;
            _logo.localScale = Vector3.one * (1f + Mathf.Sin(_t * 2.2f) * 0.025f);
            _logo.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(_t * 1.1f) * 2f);

            for (int i = 0; i < _bees.Length; i++)
            {
                float a = _t * (1.1f + i * 0.25f) + i * 2.1f;
                float rx = 280 + i * 40, ry = 90 + i * 25;
                _bees[i].anchoredPosition = new Vector2(Mathf.Cos(a) * rx, Mathf.Sin(a * 2f) * ry * 0.5f + 70 + i * 20);
                float vx = -Mathf.Sin(a);
                float size = 0.8f + i * 0.1f;
                _bees[i].localScale = new Vector3(vx >= 0 ? size : -size, size, 1);
            }
        }
    }
}
