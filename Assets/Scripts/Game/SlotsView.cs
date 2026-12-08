using System;
using System.Collections.Generic;
using PixelHive.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>The row of waiting slots. Slots never compact; a box keeps the index it landed in.</summary>
    public sealed class SlotsView : MonoBehaviour
    {
        private readonly List<RectTransform> _frames = new List<RectTransform>();
        private RectTransform _rt;
        private float _slotW;

        public float SlotWidth => _slotW;
        public RectTransform Rect => _rt;

        public static SlotsView Create(Transform parent, GameLayout layout)
        {
            var rt = Ui.Rect("Slots", parent).BottomCenter(layout.SlotsY, layout.Width - 40, layout.SlotH);
            var v = rt.gameObject.AddComponent<SlotsView>();
            v._rt = rt;
            return v;
        }

        /// <summary>(Re)lays out frames for the active slot count. New frames pop in (Add Slot booster).</summary>
        public void Relayout(int active, float boxW)
        {
            float w = _rt.sizeDelta.x, h = _rt.sizeDelta.y;
            _slotW = Mathf.Min(boxW + 12, w / active - 10);
            float total = active * (_slotW + 10) - 10;
            for (int i = 0; i < active; i++)
            {
                if (i >= _frames.Count)
                {
                    var img = Instantiate(PrefabLibrary.Current.slot, _rt, false);
                    img.name = "Slot" + i;
                    img.rectTransform.anchorMin = img.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                    _frames.Add(img.rectTransform);
                    if (i >= 5) Tween.PopIn(img.transform);
                }
                _frames[i].sizeDelta = new Vector2(_slotW, h);
                _frames[i].anchoredPosition = new Vector2(-total / 2f + _slotW / 2f + i * (_slotW + 10), 0);
            }
        }

        public Vector3 SlotWorld(int slot) => _frames[slot].position;

        public void Seat(BoxView v, int slot, float boxH, bool animate)
        {
            v.transform.SetParent(_rt, true);
            v.Rect.sizeDelta = new Vector2(_slotW - 8, boxH);
            if (!animate) { v.transform.position = SlotWorld(slot); return; }
            Tween.MoveTo(v.transform, SlotWorld(slot), 0.22f, Tween.OutCubic, () => { if (v) Tween.Punch(v.transform, 0.15f); });
        }
    }
}
