using System;
using UnityEngine;

namespace PixelHive.Game
{
    public sealed class LevelSelectPopup : MonoBehaviour
    {
        private const int PerRow = 5;
        private const float Cell = 172;

        [SerializeField] private PopupShell _shell;
        [SerializeField] private RectTransform _grid;
        [SerializeField] private JuicyButton _close;

        public void Show(GameServices services, Action<int> onPick)
        {
            var progress = services.Progress;
            int count = services.Levels.Count;
            int rows = (count + PerRow - 1) / PerRow;
            float gridTop = PopupLayout.RibbonClear + 20, gridH = rows * Cell;
            float h = gridTop + gridH + 20 + PopupLayout.ButtonsHeight(1);
            _shell.Open(990, h, "Levels", Palette.Green);

            _grid.AtTop(gridTop, PerRow * Cell, gridH);
            int highest = progress.HighestLevel;
            for (int i = 1; i <= count; i++)
            {
                int k = i - 1, id = i;
                bool open = progress.UnlockAll || i <= highest;
                var tile = Instantiate(services.Prefabs.levelButton, _grid, false);
                tile.Bind(id, open, progress.IsCompleted(i), services.Art, () =>
                {
                    if (!open) { services.Audio.Play(Sound.Error); return; }
                    _shell.Close();
                    onPick(id);
                });
                tile.Rect.anchoredPosition = new Vector2(k % PerRow * Cell + Cell / 2f, -(k / PerRow) * Cell - Cell / 2f);
                Tween.PopIn(tile.Rect, 0.25f + k * 0.01f);
            }
            Ui.BindButtons(_grid, services.Feedback);
            _close.OnClick = _shell.Close;
        }
    }
}
