using UnityEngine;

namespace PixelHive.Game
{
    public enum Icon
    {
        Pause, Play, Retry, Plus, Bolt, Eye, Shuffle, Gear, Home, Picture, Grid, Sound, Mute, Music, Lock, Star, Check, Close, Hand, Vibrate
    }

    /// <summary>
    /// Central access to the game's art (from the <see cref="ArtLibrary"/> asset) and the shared colour palette.
    /// Tintable sprites (buttons, crates, slots, icons) are authored in greyscale/white and coloured via Image.color.
    /// </summary>
    public static class Art
    {
        private static ArtLibrary _lib;

        public static void Init(ArtLibrary library) => _lib = library;
        public static ArtLibrary Library => _lib;

        // ------------------------------------------------------------------ palette
        public static readonly Color Honey = Hex("#FFC93C");
        public static readonly Color HoneyDark = Hex("#F29A1F");
        public static readonly Color Cream = Hex("#FFF6E0");
        public static readonly Color Dirt = Hex("#F1D9A8");
        public static readonly Color DirtDark = Hex("#C98F4F");
        public static readonly Color Ink = Hex("#3A2A1E");
        public static readonly Color SlotEmpty = Hex("#D9B37A");
        public static readonly Color Panel = Hex("#FFF4DC");
        public static readonly Color Green = Hex("#43C85A");
        public static readonly Color Blue = Hex("#3D9BF0");
        public static readonly Color Red = Hex("#F2554C");
        public static readonly Color Purple = Hex("#9B6BF2");
        public static readonly Color Orange = Hex("#FF8A3D");
        public static readonly Color Mystery = Hex("#8E7BB8");
        public static readonly Color Sky = Hex("#9ED8FA");
        public static readonly Color SkyTop = Hex("#5DB5F2");
        public static readonly Color Grass = Hex("#7BCB4E");
        public static readonly Color GrassDark = Hex("#4E9E35");

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out var c);
            return c;
        }

        public static Color Darken(Color c, float k) => new Color(c.r * (1 - k), c.g * (1 - k), c.b * (1 - k), c.a);
        public static Color Lighten(Color c, float k) => new Color(c.r + (1 - c.r) * k, c.g + (1 - c.g) * k, c.b + (1 - c.b) * k, c.a);
        public static float Luma(Color c) => 0.299f * c.r + 0.587f * c.g + 0.114f * c.b;

        // ------------------------------------------------------------------ sprites

        public static Sprite Button() => _lib.button;
        public static Sprite Crate() => _lib.crate;
        public static Sprite Socket() => _lib.slot;
        public static Sprite Panel9() => _lib.panel;
        public static Sprite Frame() => _lib.frame;

        public static Sprite RoundedRect(int radius)
        {
            switch (radius)
            {
                case 12: return _lib.rounded12;
                case 36: return _lib.rounded36;
                case 40: return _lib.rounded40;
                default: return _lib.rounded30;
            }
        }

        public static Sprite IconSprite(Icon icon) => _lib.icons[(int)icon];

        public static Sprite BeeBody() => _lib.beeBody;
        public static Sprite BeeWing() => _lib.beeWing;
        public static Sprite Hive() => _lib.hive;

        public static Sprite Circle() => _lib.circle;
        public static Sprite Glow() => _lib.glow;
        public static Sprite HexSprite() => _lib.hex;
        public static Sprite Sparkle() => _lib.sparkle;
        public static Sprite Square() => _lib.square;
        public static Sprite StarSprite() => _lib.star;
        public static Sprite ShineBand() => _lib.shine;

        public static Sprite Cloud() => _lib.cloud;
        public static Sprite Hills() => _lib.hills;
        public static Sprite GrassEdge() => _lib.grassEdge;
        public static Texture2D SkyTexture() => _lib.sky;
        public static Texture2D DirtTexture() => _lib.soil;
        public static Texture2D HoneycombTexture() => _lib.honeycomb;

        public static Font Font => _lib != null ? _lib.font : null;

        // ------------------------------------------------------------------ pixel blocks

        /// <summary>Draws one bevelled "cube" cell into a board texture buffer (the chunky pixel look).</summary>
        public static void DrawCell(Color32[] buf, int texW, int cx, int cy, int cell, Color c, float alpha = 1f)
        {
            Color32 hi = Lighten(c, 0.38f), lo = Darken(c, 0.22f), gap = Darken(c, 0.5f), mid = c;
            hi.a = lo.a = gap.a = mid.a = (byte)(alpha * 255);
            int baseIdx = cy * cell * texW + cx * cell;
            for (int y = 0; y < cell; y++)
            {
                int row = baseIdx + y * texW;
                for (int x = 0; x < cell; x++)
                {
                    Color32 px;
                    if (x == 0 || y == 0) px = gap;
                    else if (y >= cell - 2 || x <= 2) px = hi;
                    else if (y <= 2 || x >= cell - 2) px = lo;
                    else px = mid;
                    buf[row + x] = px;
                }
            }
        }

        public static void ClearCell(Color32[] buf, int texW, int cx, int cy, int cell)
        {
            var clear = new Color32(0, 0, 0, 0);
            int baseIdx = cy * cell * texW + cx * cell;
            for (int y = 0; y < cell; y++)
            {
                int row = baseIdx + y * texW;
                for (int x = 0; x < cell; x++) buf[row + x] = clear;
            }
        }

    }
}
