using System;
using System.Collections.Generic;
using PixelHive.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>Top bar: pause, level pill with a progress bar (how much of the picture is eaten), retry.</summary>
    public sealed class HudView : MonoBehaviour
    {
        private RectTransform _fill;
        private float _shown;

        public static HudView Create(Transform parent, GameLayout layout, int levelId, string levelName, Action onSettings, Action onRetry)
        {
            var hud = Ui.Rect("Hud", parent);
            hud.anchorMin = new Vector2(0, 1);
            hud.anchorMax = new Vector2(1, 1);
            hud.pivot = new Vector2(0.5f, 1);
            hud.sizeDelta = new Vector2(0, layout.HudH);
            hud.anchoredPosition = Vector2.zero;
            var v = hud.gameObject.AddComponent<HudView>();

            var pause = Ui.Button("Pause", hud, null, Art.HoneyDark, onSettings, 48, Icon.Pause);
            ((RectTransform)pause.transform).Place(0, 0.5f, 112, 104).anchoredPosition = new Vector2(84, 0);

            var pill = Ui.Image("LevelPill", hud, Art.Hex("#5A3517"), Art.RoundedRect(40), true);
            pill.rectTransform.Place(0.5f, 0.5f, 470, 112);
            var title = Ui.Text("Level", pill.transform, $"Level {levelId}", 46, Color.white, TextAnchor.MiddleCenter, true);
            title.rectTransform.Anchor(0, 0.38f, 1, 1);
            var track = Ui.Image("Track", pill.transform, Art.Hex("#2E1A0B"), Art.RoundedRect(12), true);
            track.rectTransform.Anchor(0.08f, 0.14f, 0.92f, 0.36f);
            var fill = Ui.Image("Fill", track.transform, Art.Honey, Art.RoundedRect(12), true);
            v._fill = fill.rectTransform;
            v._fill.anchorMin = Vector2.zero;
            v._fill.anchorMax = new Vector2(0.001f, 1);
            v._fill.offsetMin = v._fill.offsetMax = Vector2.zero;
            Ui.Text("Name", hud, levelName, 30, Art.Ink).rectTransform.Place(0.5f, 0f, 500, 40).anchoredPosition = new Vector2(0, -14);

            var retry = Ui.Button("Retry", hud, null, Art.Blue, onRetry, 48, Icon.Retry);
            ((RectTransform)retry.transform).Place(1, 0.5f, 112, 104).anchoredPosition = new Vector2(-84, 0);
            return v;
        }

        /// <summary>0..1 share of the picture eaten. Eased towards the target so it glides.</summary>
        public void SetProgress(float p) => _target = p;
        private float _target;

        private void Update()
        {
            if (Mathf.Abs(_shown - _target) < 0.0005f) return;
            _shown = Mathf.Lerp(_shown, _target, Time.deltaTime * 8f);
            _fill.anchorMax = new Vector2(Mathf.Max(0.001f, _shown), 1);
        }
    }
}
