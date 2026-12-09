using System;
using PixelHive.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>
    /// Free Pick booster: every crate of every column is shown and any one can be taken.
    /// Reports (column, depth), or (-1, -1) when cancelled.
    /// </summary>
    public sealed class FreePickPopup : MonoBehaviour
    {
        [SerializeField] private Image _dim;
        [SerializeField] private RectTransform _area;
        [SerializeField] private JuicyButton _cancel;

        public void Show(GameState state, BoardView board, BoxView cratePrefab, UiFeedback feedback, Action<int, int> done)
        {
            var root = ((RectTransform)transform).Fill();
            var dim = _dim;
            Tween.Value(dim, 0.2f, k => { if (dim) dim.color = new Color(0.08f, 0.05f, 0.02f, 0.75f * k); });

            int cols = state.Columns.Count;
            int maxDepth = 1;
            foreach (var c in state.Columns) maxDepth = Mathf.Max(maxDepth, c.Count);
            Canvas.ForceUpdateCanvases();
            float areaW = root.rect.width - 60, areaH = root.rect.height * 0.62f;
            float colW = areaW / 5f;
            float boxW = colW - 16;
            float boxH = Mathf.Min(118, (areaH - 20) / maxDepth - 12);
            float rowH = boxH + 12;

            _area.Place(0.5f, 0.5f, areaW, areaH);
            _area.anchoredPosition = new Vector2(0, 40);

            for (int c = 0; c < cols; c++)
            {
                var col = state.Columns[c];
                for (int d = 0; d < col.Count; d++)
                {
                    var box = col[d];
                    var v = BoxView.Create(cratePrefab, _area, box, board.ColorOf(box.Color), boxW, boxH);
                    v.Rect.anchorMin = v.Rect.anchorMax = new Vector2(0, 1);
                    v.Rect.anchoredPosition = new Vector2(colW * c + colW / 2f + (areaW - cols * colW) / 2f, -boxH / 2f - d * rowH);
                    int cc = c, dd = d;
                    var btn = v.gameObject.AddComponent<JuicyButton>();
                    btn.Bind(feedback);
                    btn.OnClick = () =>
                    {
                        Destroy(gameObject);
                        done(cc, dd);
                    };
                    Tween.PopIn(v.transform, 0.2f + d * 0.03f);
                }
            }

            _cancel.OnClick = () =>
            {
                Destroy(gameObject);
                done(-1, -1);
            };
        }
    }
}
