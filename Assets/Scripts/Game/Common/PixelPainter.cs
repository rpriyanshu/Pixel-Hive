using PixelHive.Core;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>Draws the chunky bevelled pixel blocks into texture buffers.</summary>
    public static class PixelPainter
    {
        public static void DrawCell(Color32[] buf, int texW, int cx, int cy, int cell, Color c, float alpha = 1f)
        {
            Color32 hi = Palette.Lighten(c, 0.38f), lo = Palette.Darken(c, 0.22f), gap = Palette.Darken(c, 0.5f), mid = c;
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

        /// <summary>Finished picture of a level, for the gallery and the victory screen.</summary>
        public static Texture2D RenderLevel(LevelData l, int cell)
        {
            var tex = new Texture2D(l.width * cell, l.height * cell, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            var buf = new Color32[tex.width * tex.height];
            var colors = new Color[l.palette.Length];
            for (int i = 0; i < colors.Length; i++) colors[i] = Palette.Hex(l.palette[i]);
            for (int y = 0; y < l.height; y++)
                for (int x = 0; x < l.width; x++)
                {
                    int c = l.pixels[y * l.width + x];
                    if (c < 0) continue;
                    DrawCell(buf, tex.width, x, l.height - 1 - y, cell, colors[c]);
                }
            tex.SetPixels32(buf);
            tex.Apply();
            return tex;
        }
    }
}
