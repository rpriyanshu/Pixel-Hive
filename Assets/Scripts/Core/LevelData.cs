using System;

namespace PixelHive.Core
{
    /// <summary>
    /// Serialized level definition. Loaded from JSON (Resources/Levels/level_XX.json) via JsonUtility.
    /// Pixels are row-major, y = 0 is the TOP row of the picture; the BOTTOM row (y = Height-1) is the
    /// open edge the bees start eating from.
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
        /// <summary>Palette index per cell. Length = width * height.</summary>
        public int[] pixels;
        public int slots = 5;
        public ColumnData[] columns;

        /// <summary>Solver-measured metadata written by the level generator (informational).</summary>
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
