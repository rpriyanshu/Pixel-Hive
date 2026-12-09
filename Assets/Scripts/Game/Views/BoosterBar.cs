using System;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>The four booster buttons. Refreshes on <see cref="PlayerProgress.Changed"/>, never polls.</summary>
    public sealed class BoosterBar : MonoBehaviour
    {
        [Serializable]
        private struct Slot
        {
            public JuicyButton button;
            public GameObject badge;
            public Image badgeImage;
            public Text count;
            public GameObject lockGroup;
            public Text lockLevel;
        }

        [SerializeField] private Slot[] _slots = new Slot[Boosters.Count];
        [SerializeField] private Text _speedTimer;

        private PlayerProgress _progress;
        private int _level;
        private int _lastSecond = -1;

        public void Bind(PlayerProgress progress, int level, Action<BoosterType> onUse)
        {
            _progress = progress;
            _level = level;
            for (int i = 0; i < _slots.Length; i++)
            {
                var type = (BoosterType)i;
                _slots[i].button.OnClick = () => onUse(type);
            }
            _progress.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_progress != null) _progress.Changed -= Refresh;
        }

        private void Refresh()
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                var type = (BoosterType)i;
                var s = _slots[i];
                bool unlocked = _progress.IsBoosterUnlocked(type, _level);
                int count = _progress.BoosterCount(type);
                s.badge.SetActive(unlocked);
                s.count.text = Ui.Num(count);
                s.badgeImage.color = count > 0 ? Palette.Red : Palette.BadgeEmpty;
                s.lockGroup.SetActive(!unlocked);
                s.lockLevel.text = $"Lv {_progress.UnlockLevel(type)}";
                s.button.Icon.enabled = unlocked;
                s.button.Body.color = unlocked ? Boosters.Colors[i] : Palette.Disabled;
            }
        }

        private void Update()
        {
            if (_progress == null) return;
            int left = Mathf.CeilToInt(_progress.SpeedEndsAt - Time.realtimeSinceStartup);
            if (left == _lastSecond) return;
            _lastSecond = left;
            _speedTimer.text = left > 0 ? $"{left / 60}:{left % 60:00}" : "";
        }
    }
}
