namespace PixelHive.Game
{
    /// <summary>
    /// Popup content is placed top-down from the panel's top edge and buttons stack up from the bottom, so
    /// each popup can size its panel from what it actually shows.
    /// </summary>
    public static class PopupLayout
    {
        public const float Margin = 56f;       // panel edge to the first button
        public const float ButtonH = 124f;
        public const float ButtonGap = 26f;
        public const float RibbonClear = 110f; // space the title ribbon takes from the top of the panel

        public static float ButtonsHeight(int count) => count == 0 ? 0 : Margin + count * ButtonH + (count - 1) * ButtonGap;

        /// <summary>Bottom offset of a stacked button; 0 is the lowest.</summary>
        public static float ButtonY(int fromBottom) => Margin + fromBottom * (ButtonH + ButtonGap);
    }
}
