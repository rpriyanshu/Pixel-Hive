using UnityEngine;

namespace PixelHive.Game
{
    public enum BoosterType { AddSlot = 0, Speed = 1, FreePick = 2, Shuffle = 3 }

    /// <summary>Fixed booster presentation data. Tunable numbers live in <see cref="GameConfig"/>.</summary>
    public static class Boosters
    {
        public const int Count = 4;

        public static readonly string[] Names = { "Add Slot", "Speed", "Free Pick", "Shuffle" };

        public static readonly string[] Blurb =
        {
            "Adds one more waiting slot for this level.",
            "Bees fly twice as fast for 60 seconds.",
            "See every box and take ANY one, not just the front.",
            "Re-deals the box grid (always into a layout you can still win).",
        };

        public static readonly Color[] Colors =
        {
            Palette.Hex("#4CC35A"), Palette.Hex("#4A9BEA"), Palette.Hex("#FF8A3D"), Palette.Hex("#B36BE6"),
        };
    }
}
