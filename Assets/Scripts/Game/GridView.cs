using System;
using System.Collections.Generic;
using PixelHive.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>Box grid: 5 columns, front box on top, 3 rows visible (deeper ones clipped by a mask).</summary>
    public sealed class GridView : MonoBehaviour
    {
        private RectTransform _content;
        private GameLayout _layout;

        public Transform Content => _content;

        public static GridView Create(Transform parent, GameLayout layout)
        {
            // Tray: dark wooden rim + tiled honeycomb floor; the content is clipped to the floor.
            var rim = Ui.Image("Tray", parent, Art.Hex("#8A5523"), Art.RoundedRect(36), true);
            rim.rectTransform.BottomCenter(layout.GridY - 8, layout.Width - 14, layout.GridH + 16);
            var shadow = rim.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.25f, 0.12f, 0.03f, 0.35f);
            shadow.effectDistance = new Vector2(0, -8);
            var floor = Ui.Raw("Comb", rim.transform, Art.HoneycombTexture());
            floor.rectTransform.Fill().offsetMin = new Vector2(10, 10);
            floor.rectTransform.offsetMax = new Vector2(-10, -10);
            var tex = Art.HoneycombTexture();
            floor.uvRect = new Rect(0, 0, (layout.Width - 34) / tex.width, layout.GridH / tex.height);
            floor.gameObject.AddComponent<RectMask2D>();
            var v = floor.gameObject.AddComponent<GridView>();
            v._layout = layout;
            v._content = Ui.Rect("Content", floor.transform).Fill();
            return v;
        }

        public Vector2 CellPosition(int column, int depth, int columnCount)
        {
            float gridW = _layout.Width - 34;
            float colW = gridW / GameLayout.Columns;
            float startX = (gridW - columnCount * colW) / 2f;
            return new Vector2(startX + colW * column + colW / 2f, -20 - _layout.BoxH / 2f - depth * _layout.RowH);
        }

        /// <summary>Positions every grid box. Only boxes whose target changed are tweened.</summary>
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
