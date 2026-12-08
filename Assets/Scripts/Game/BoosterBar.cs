using System;
using System.Collections.Generic;
using PixelHive.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>Booster buttons. Event-driven: refreshes only when Progress changes.</summary>
    public sealed class BoosterBar : MonoBehaviour
    {
        private static readonly Icon[] Icons = { Icon.Plus, Icon.Bolt, Icon.Eye, Icon.Shuffle };

        private int _level;
        private readonly Image[] _bodies = new Image[4];
        private readonly Image[] _icons = new Image[4];
        private readonly GameObject[] _badges = new GameObject[4];
        private readonly Text[] _counts = new Text[4];
        private readonly GameObject[] _locks = new GameObject[4];
        private readonly Text[] _lockText = new Text[4];
        private Text _speedTimer;
        private int _lastSecond = -1;

        public static BoosterBar Create(Transform parent, GameLayout layout, int level, Action<BoosterType> onUse)
        {
            var bar = Ui.Rect("Boosters", parent).BottomBand(layout.BoostY, layout.BoostH, 20);
            var v = bar.gameObject.AddComponent<BoosterBar>();
            v._level = level;
            for (int i = 0; i < 4; i++)
            {
                var type = (BoosterType)i;
                var cell = Ui.Rect("B" + i, bar).Anchor(i / 4f, 0, (i + 1) / 4f, 1);
                var btn = Ui.Button("Button", cell, null, Boosters.Colors[i], () => onUse(type), 60, Icons[i]);
                ((RectTransform)btn.transform).Place(0.5f, 0.6f, 156, 128);
                v._bodies[i] = btn.GetComponent<Image>();
                v._icons[i] = Ui.ButtonIcon(btn);
                Ui.Text("Name", cell, Boosters.Names[i], 30, Art.Ink).rectTransform.Place(0.5f, 0.08f, 240, 40);

                var badge = Ui.Image("Badge", btn.transform, Art.Red, Art.Circle());
                badge.rectTransform.Place(1f, 1f, 58, 58).anchoredPosition = new Vector2(-8, -8);
                var ring = badge.gameObject.AddComponent<Outline>();
                ring.effectColor = Color.white;
                ring.effectDistance = new Vector2(3, -3);
                v._badges[i] = badge.gameObject;
                v._counts[i] = Ui.Text("Count", badge.transform, "0", 34, Color.white);
                v._counts[i].rectTransform.Fill().offsetMin = new Vector2(0, 3);

                var lockGo = Ui.Rect("Lock", btn.transform).Fill();
                Ui.IconImage(lockGo, Icon.Lock, new Color(1, 1, 1, 0.95f), 52).rectTransform.anchoredPosition = new Vector2(0, 14);
                v._lockText[i] = Ui.Text("Lv", lockGo, "", 28, Color.white, TextAnchor.MiddleCenter, true);
                v._lockText[i].rectTransform.Place(0.5f, 0.2f, 140, 36);
                v._locks[i] = lockGo.gameObject;

                if (type == BoosterType.Speed)
                {
                    v._speedTimer = Ui.Text("Timer", cell, "", 28, Art.Blue, TextAnchor.MiddleCenter);
                    v._speedTimer.rectTransform.Place(0.5f, 1.02f, 200, 34);
                }
            }
            Progress.Changed += v.Refresh;
            v.Refresh();
            return v;
        }

        private void OnDestroy() => Progress.Changed -= Refresh;

        public void Refresh()
        {
            for (int i = 0; i < 4; i++)
            {
                var type = (BoosterType)i;
                bool unlocked = Progress.IsBoosterUnlocked(type, _level);
                int count = Progress.BoosterCount(type);
                _badges[i].SetActive(unlocked);
                _counts[i].text = Ui.Num(count);
                _badges[i].GetComponent<Image>().color = count > 0 ? Art.Red : Art.Hex("#9A8F86");
                _locks[i].SetActive(!unlocked);
                _lockText[i].text = $"Lv {Boosters.UnlockLevel[i]}";
                _icons[i].enabled = unlocked;
                _bodies[i].color = unlocked ? Boosters.Colors[i] : Art.Hex("#A39889");
            }
        }

        private void Update()
        {
            // Speed timer text changes at most once per second.
            int left = Mathf.CeilToInt(Progress.SpeedEndsAt - Time.realtimeSinceStartup);
            if (left == _lastSecond) return;
            _lastSecond = left;
            _speedTimer.text = left > 0 ? $"{left / 60}:{left % 60:00}" : "";
        }
    }
}
