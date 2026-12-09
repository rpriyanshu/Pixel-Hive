using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>The row of waiting slots. Slots never compact: a crate keeps the slot it landed in.</summary>
    public sealed class SlotsView : MonoBehaviour
    {
        private readonly List<RectTransform> _frames = new List<RectTransform>();
        private Image _slotPrefab;
        private float _slotW;

        public RectTransform Rect => (RectTransform)transform;

        public void Init(Image slotPrefab) => _slotPrefab = slotPrefab;

        /// <summary>Lays out frames for the active slot count; extra ones (Add Slot) pop in.</summary>
        public void Relayout(int active, float boxW)
        {
            float w = Rect.sizeDelta.x, h = Rect.sizeDelta.y;
            _slotW = Mathf.Min(boxW + 12, w / active - 10);
            float total = active * (_slotW + 10) - 10;
            for (int i = 0; i < active; i++)
            {
                if (i >= _frames.Count)
                {
                    var img = Instantiate(_slotPrefab, Rect, false);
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
            v.transform.SetParent(Rect, true);
            v.Rect.sizeDelta = new Vector2(_slotW - 8, boxH);
            if (!animate) { v.transform.position = SlotWorld(slot); return; }
            Tween.MoveTo(v.transform, SlotWorld(slot), 0.22f, Tween.OutCubic, () => { if (v) Tween.Punch(v.transform, 0.15f); });
        }
    }
}
