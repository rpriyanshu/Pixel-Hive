using System;

namespace PixelHive.Core
{
    /// <summary>
    /// A level as written by the generator (JSON) and stored in a LevelAsset. Pixels are row-major with
    /// y = 0 at the TOP; the bottom row is the open edge the bees start eating from.
    /// </summary>
    [Serializable]
    public sealed class LevelData
    {
        public int id;
        public string name;
        public int width;
        public int height;
        /// <summary>Palette as hex strings ("#RRGGBB"). Pixel values index into this.</summary>
        public string[] palette;
        /// <summary>Palette index per cell, -1 = transparent.</summary>
        public int[] pixels;
        public int slots = 5;
        public ColumnData[] columns;

        public int difficulty;

        public int CellCount => width * height;
    }

    [Serializable]
    public sealed class ColumnData
    {
        /// <summary>Index 0 is the FRONT (tappable) box.</summary>
        public BoxData[] boxes;
    }

    [Serializable]
    public sealed class BoxData
    {
        public int color;
        public int count;
        /// <summary>Mystery box: color hidden until it reaches the front of its column.</summary>
        public bool mystery;
    }
}
