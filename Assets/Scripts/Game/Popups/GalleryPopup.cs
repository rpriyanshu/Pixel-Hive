using System;
using PixelHive.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    public sealed class GalleryPopup : MonoBehaviour
    {
        private const int PerRow = 5;
        private const float Cell = 172;

        [SerializeField] private PopupShell _shell;
        [SerializeField] private Text _count;
        [SerializeField] private RectTransform _grid;
        [SerializeField] private JuicyButton _close;

        public void Show(GameServices services, Action<LevelData> onOpen)
        {
            var levels = services.Levels;
            var progress = services.Progress;
            int rows = (levels.Count + PerRow - 1) / PerRow;
            const float countTop = PopupLayout.RibbonClear, countH = 56;
            float gridTop = countTop + countH + 16, gridH = rows * (Cell + 22);
            float h = gridTop + gridH + 20 + PopupLayout.ButtonsHeight(1);
            _shell.Open(990, h, "Gallery", Palette.Blue);

            _count.text = $"Completed {progress.CompletedCount()} / {levels.Count}";
            _grid.AtTop(gridTop, PerRow * Cell, gridH);
            for (int i = 1; i <= levels.Count; i++)
            {
                int k = i - 1;
                var level = levels.Get(i);
                var cell = Instantiate(services.Prefabs.galleryCell, _grid, false);
                cell.Bind(i, level, progress.IsCompleted(i), () => onOpen(level));
                cell.Rect.anchoredPosition = new Vector2(k % PerRow * Cell + Cell / 2f, -(k / PerRow) * (Cell + 22) - Cell / 2f);
                Tween.PopIn(cell.transform, 0.25f + k * 0.01f);
            }
            Ui.BindButtons(_grid, services.Feedback);
            _close.OnClick = _shell.Close;
        }
    }
}
