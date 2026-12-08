using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>Title screen: drifting clouds, bouncing logo, bees circling the hive, play/levels/gallery/settings.</summary>
    public sealed class MenuScreen : MonoBehaviour
    {
        private App _app;
        private RectTransform _root, _popups, _title;
        private RectTransform[] _bees, _clouds;
        private Text _play;
        private float _t;

        public static MenuScreen Create(App app, Transform parent)
        {
            var rt = Ui.Rect("MenuScreen", parent).Fill();
            var m = rt.gameObject.AddComponent<MenuScreen>();
            m._app = app;
            m._root = rt;
            m.Build();
            return m;
        }

        private void Build()
        {
            var back = _app.Backdrop; // full-screen scenery (fills tablets / wide screens edge to edge)
            Ui.Raw("Sky", back, Art.SkyTexture()).rectTransform.Fill();
            _clouds = new RectTransform[4];
            for (int i = 0; i < _clouds.Length && !Perf.Lite; i++)
            {
                var c = Clouds.Spawn(back, new Color(1, 1, 1, 0.92f)).rectTransform;
                float w = 300 - i * 45;
                c.anchorMin = c.anchorMax = new Vector2(0, 1);
                c.sizeDelta = new Vector2(w, w / 2);
                c.anchoredPosition = new Vector2(100 + i * 290, -140 - (i % 2) * 170 - i * 30);
                _clouds[i] = c;
            }

            Ui.Image("Hills", back, Color.white, Art.Hills()).rectTransform.Anchor(0, 0.3f, 1, 0.44f);
            var dirt = Ui.Raw("Dirt", back, Art.DirtTexture());
            dirt.rectTransform.Anchor(0, 0, 1, 0.33f);
            Canvas.ForceUpdateCanvases();
            dirt.uvRect = new Rect(0, 0, back.rect.width / 160f, back.rect.height * 0.33f / 160f);
            Ui.Image("Grass", back, Color.white, Art.GrassEdge()).rectTransform.Anchor(0, 0.315f, 1, 0.345f);

            // Logo
            _title = Ui.Rect("Logo", _root).Place(0.5f, 0.8f, 1000, 420);
            var title = Ui.Text("Title", _title, "PIXEL\nHIVE", 190, Art.Honey, TextAnchor.MiddleCenter, true);
            title.rectTransform.Fill();
            title.lineSpacing = 0.82f;
            var o = title.GetComponent<Outline>();
            o.effectColor = Art.Hex("#5A3517");
            o.effectDistance = new Vector2(8, -8);
            foreach (var sh in title.GetComponents<Shadow>())
                if (sh.GetType() == typeof(Shadow)) sh.effectDistance = new Vector2(0, -16); // Outline derives from Shadow
            Ui.Text("Tag", _root, "Feed the hive. Clear the picture!", 44, Color.white, TextAnchor.MiddleCenter, true)
                .rectTransform.Place(0.5f, 0.655f, 1000, 70);

            // Hive with bees circling it
            var hive = Ui.Image("Hive", _root, Color.white, Art.Hive()).rectTransform;
            hive.Place(0.5f, 0.47f, 440, 344);
            Tween.PopIn(hive, 0.6f);
            _bees = new RectTransform[3];
            for (int i = 0; i < _bees.Length; i++)
            {
                var b = Ui.Rect("Bee", _root).Place(0.5f, 0.47f, 110, 110);
                Ui.Image("Body", b, Color.white, Art.BeeBody()).rectTransform.Fill();
                _bees[i] = b;
            }

            // Buttons
            var play = Ui.Button("Play", _root, $"Level {Progress.CurrentLevel}", Art.Green,
                () => _app.StartLevel(Progress.CurrentLevel), 74, Icon.Play);
            ((RectTransform)play.transform).Place(0.5f, 0.235f, 660, 200);
            _play = play.GetComponentInChildren<Text>();
            Tween.PopIn(play.transform, 0.5f);

            var levels = Ui.Button("Levels", _root, "Levels", Art.HoneyDark, () => Popups.LevelSelect(_popups, id => _app.StartLevel(id)), 46, Icon.Grid);
            ((RectTransform)levels.transform).Place(0.27f, 0.1f, 380, 150);
            var gallery = Ui.Button("Gallery", _root, "Gallery", Art.Blue, () => Popups.Gallery(_popups), 46, Icon.Picture);
            ((RectTransform)gallery.transform).Place(0.73f, 0.1f, 380, 150);

            var settings = Ui.Button("Settings", _root, null, Art.Purple,
                () => Popups.Settings(_popups, false, null, null, null, Refresh), 54, Icon.Gear);
            ((RectTransform)settings.transform).Place(1f, 1f, 124, 116).anchoredPosition = new Vector2(-90, -90);

            _popups = Ui.Rect("Popups", _root).Fill();
        }

        private void Refresh()
        {
            if (_play) _play.text = $"Level {Progress.CurrentLevel}";
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _t += dt;
            _title.localScale = Vector3.one * (1f + Mathf.Sin(_t * 2.2f) * 0.025f);
            _title.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(_t * 1.1f) * 2f);

            for (int i = 0; i < _bees.Length; i++)
            {
                float a = _t * (1.1f + i * 0.25f) + i * 2.1f;
                float rx = 280 + i * 40, ry = 90 + i * 25;
                _bees[i].anchoredPosition = new Vector2(Mathf.Cos(a) * rx, Mathf.Sin(a * 2f) * ry * 0.5f + 70 + i * 20);
                float vx = -Mathf.Sin(a);
                _bees[i].localScale = new Vector3(vx >= 0 ? 0.8f + i * 0.1f : -(0.8f + i * 0.1f), 0.8f + i * 0.1f, 1);
            }

            for (int i = 0; i < _clouds.Length && !Perf.Lite; i++)
            {
                var p = _clouds[i].anchoredPosition;
                p.x += dt * (12f + i * 5f);
                if (p.x > _app.Backdrop.rect.width + 220) p.x = -220;
                _clouds[i].anchoredPosition = p;
            }
        }
    }
}
