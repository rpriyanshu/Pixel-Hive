using UnityEngine;

namespace PixelHive.Game
{
    public static class Palette
    {
        public static readonly Color Honey = Hex("#FFC93C");
        public static readonly Color HoneyDark = Hex("#F29A1F");
        public static readonly Color Cream = Hex("#FFF6E0");
        public static readonly Color Disabled = Hex("#A39889");
        public static readonly Color BadgeEmpty = Hex("#9A8F86");
        public static readonly Color Green = Hex("#43C85A");
        public static readonly Color Blue = Hex("#3D9BF0");
        public static readonly Color Red = Hex("#F2554C");
        public static readonly Color Purple = Hex("#9B6BF2");
        public static readonly Color Mystery = Hex("#8E7BB8");

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out var c);
            return c;
        }

        public static Color Darken(Color c, float k) => new Color(c.r * (1 - k), c.g * (1 - k), c.b * (1 - k), c.a);
        public static Color Lighten(Color c, float k) => new Color(c.r + (1 - c.r) * k, c.g + (1 - c.g) * k, c.b + (1 - c.b) * k, c.a);
    }
}
