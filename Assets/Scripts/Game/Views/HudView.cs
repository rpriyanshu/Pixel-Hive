using System;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>Top bar: pause, level pill with a progress bar (share of the picture eaten), retry.</summary>
    public sealed class HudView : MonoBehaviour
    {
        [SerializeField] private JuicyButton _pause;
        [SerializeField] private JuicyButton _retry;
        [SerializeField] private Text _level;
        [SerializeField] private Text _name;
        [SerializeField] private RectTransform _fill;

        private float _shown, _target;

        public void Bind(int levelId, string levelName, Action onSettings, Action onRetry)
        {
            _level.text = $"Level {levelId}";
            _name.text = levelName;
            _pause.OnClick = onSettings;
            _retry.OnClick = onRetry;
        }

        /// <summary>0..1; the bar eases towards it.</summary>
        public void SetProgress(float p) => _target = p;

        private void Update()
        {
            if (Mathf.Abs(_shown - _target) < 0.0005f) return;
            _shown = Mathf.Lerp(_shown, _target, Time.deltaTime * 8f);
            _fill.anchorMax = new Vector2(Mathf.Max(0.001f, _shown), 1);
        }
    }
}
