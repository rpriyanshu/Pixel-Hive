using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>
    /// Vertical layout of the gameplay screen, computed once from the stage size (fixed 1080x1920 canvas units).
    /// Fixed-height bands are stacked from the bottom; the picture takes whatever height is left.
    /// </summary>
    public readonly struct GameLayout
    {
        public const int Columns = 5;
        public const int VisibleRows = 3;

        public readonly float Width, Height;
        public readonly float ColW, BoxW, BoxH, RowH;
        public readonly float BoostY, BoostH;
        public readonly float GridY, GridH;
        public readonly float SlotsY, SlotH;
        public readonly float HiveY, HiveH;
        public readonly float BoardBottom, BoardTop, HudH;

        public GameLayout(float width, float height)
        {
            Width = width;
            Height = height;
            ColW = (width - 60) / Columns;
            BoxW = ColW - 16;
            BoxH = Mathf.Min(118, BoxW * 0.66f);
            RowH = BoxH + 14;

            BoostY = 20;
            BoostH = 190;
            GridY = BoostY + BoostH + 6;
            GridH = VisibleRows * RowH + 38;
            SlotH = BoxH + 26;
            SlotsY = GridY + GridH + 22;
            HiveH = 150;
            HiveY = SlotsY + SlotH + 6;
            BoardBottom = HiveY + HiveH - 10;
            HudH = 130;
            BoardTop = height - HudH;
        }
    }
}
