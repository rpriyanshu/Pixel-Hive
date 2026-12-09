using System;
using PixelHive.Core;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>The crate tray: 5 columns, front crate on top, 3 rows visible (the rest is clipped).</summary>
    public sealed class GridView : MonoBehaviour
    {
        [SerializeField] private RectTransform _content;
        private GameLayout _layout;

        public Transform Content => _content;

        public void Init(GameLayout layout) => _layout = layout;

        public Vector2 CellPosition(int column, int depth, int columnCount)
        {
            float gridW = _layout.Width - 34;
            float colW = gridW / GameLayout.Columns;
            float startX = (gridW - columnCount * colW) / 2f;
            return new Vector2(startX + colW * column + colW / 2f, -20 - _layout.BoxH / 2f - depth * _layout.RowH);
        }

        /// <summary>Places every crate in the grid; only crates whose cell changed are animated.</summary>
        public void Layout(GameState state, Func<Box, BoxView> viewOf, bool animate)
        {
            int cols = state.Columns.Count;
            for (int c = 0; c < cols; c++)
            {
                var col = state.Columns[c];
                for (int i = 0; i < col.Count; i++)
                {
                    var v = viewOf(col[i]);
                    if (v.transform.parent != _content) v.transform.SetParent(_content, true);
                    v.Rect.anchorMin = v.Rect.anchorMax = new Vector2(0, 1);
                    v.Rect.sizeDelta = new Vector2(_layout.BoxW, _layout.BoxH);
                    v.SetDimmed(i > 0);
                    var target = CellPosition(c, i, cols);
                    if (!animate) { v.Rect.anchoredPosition = target; continue; }
                    var from = v.Rect.anchoredPosition;
                    if ((from - target).sqrMagnitude < 0.5f) continue;
                    var rt = v.Rect;
                    Tween.Value(rt, 0.25f, k => { if (rt) rt.anchoredPosition = Vector2.LerpUnclamped(from, target, k); }, Tween.OutBack);
                }
            }
        }
    }
}
