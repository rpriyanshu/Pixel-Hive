using System;
using System.Collections.Generic;

namespace PixelHive.Core
{
    /// <summary>
    /// The pixel picture and the exposure rule.
    ///
    /// Exposure rule (matches the reference game): bees enter from the bottom edge. A pixel can be taken
    /// when it is in the bottom row, or when one of its 4 neighbours has already been eaten. The picture
    /// therefore erodes upward like a cave, and outlines wall off whatever is inside them.
    ///
    /// Exposed pixels are tracked incrementally per colour, so picking a target is O(exposed of that colour)
    /// instead of O(board).
    /// </summary>
    public sealed class Board
    {
        public readonly int Width;
        public readonly int Height;
        public readonly int ColorCount;

        private readonly int[] _color;
        private readonly bool[] _present;
        private readonly int[] _remainingByColor;
        private readonly HashSet<int>[] _exposedByColor;
        private int _remaining;

        public int Remaining => _remaining;
        public int TotalCells => Width * Height;

        public Board(LevelData data)
        {
            if (data.pixels == null || data.pixels.Length != data.width * data.height)
                throw new ArgumentException($"Level {data.id}: pixel array size mismatch");

            Width = data.width;
            Height = data.height;
            ColorCount = data.palette.Length;
            _color = (int[])data.pixels.Clone();
            _present = new bool[_color.Length];
            _remainingByColor = new int[ColorCount];
            _exposedByColor = new HashSet<int>[ColorCount];
            for (int c = 0; c < ColorCount; c++) _exposedByColor[c] = new HashSet<int>();

            for (int i = 0; i < _color.Length; i++)
            {
                int c = _color[i];
                if (c < 0) continue; // transparent cell: never part of the picture, counts as open space
                _present[i] = true;
                _remainingByColor[c]++;
                _remaining++;
            }

            for (int i = 0; i < _color.Length; i++)
                if (_present[i] && ComputeExposed(i)) _exposedByColor[_color[i]].Add(i);
        }

        private Board(Board other)
        {
            Width = other.Width;
            Height = other.Height;
            ColorCount = other.ColorCount;
            _color = other._color; // immutable, safe to share
            _present = (bool[])other._present.Clone();
            _remainingByColor = (int[])other._remainingByColor.Clone();
            _exposedByColor = new HashSet<int>[ColorCount];
            for (int c = 0; c < ColorCount; c++) _exposedByColor[c] = new HashSet<int>(other._exposedByColor[c]);
            _remaining = other._remaining;
        }

        public Board Clone() => new Board(this);

        public int ColorAt(int cell) => _color[cell];
        public bool IsPresent(int cell) => _present[cell];
        public int RemainingOfColor(int color) => _remainingByColor[color];
        public int ExposedCount(int color) => _exposedByColor[color].Count;
        public IEnumerable<int> ExposedCells(int color) => _exposedByColor[color];
        public bool IsExposed(int cell) => _present[cell] && _exposedByColor[_color[cell]].Contains(cell);

        private bool ComputeExposed(int i)
        {
            int x = i % Width, y = i / Width;
            if (y == Height - 1) return true;
            if (!_present[i + Width]) return true;
            if (y > 0 && !_present[i - Width]) return true;
            if (x > 0 && !_present[i - 1]) return true;
            if (x < Width - 1 && !_present[i + 1]) return true;
            return false;
        }

        /// <summary>
        /// Deterministic target choice: lowest row first, then closest to the horizontal centre, then lowest x.
        /// (Independent of which slot the bee comes from, so the solver doesn't need slot positions.)
        /// </summary>
        public int PickTarget(int color)
        {
            int best = -1, bestY = -1, bestCenter = int.MaxValue, bestX = int.MaxValue;
            foreach (int i in _exposedByColor[color])
            {
                int x = i % Width, y = i / Width;
                int center = Math.Abs(2 * x - (Width - 1));
                if (y > bestY || (y == bestY && (center < bestCenter || (center == bestCenter && x < bestX))))
                {
                    best = i; bestY = y; bestCenter = center; bestX = x;
                }
            }
            return best;
        }

        /// <summary>Removes a pixel and exposes its neighbours. Returns false if it wasn't takeable.</summary>
        public bool Take(int cell)
        {
            if (!IsExposed(cell)) return false;
            int c = _color[cell];
            _present[cell] = false;
            _exposedByColor[c].Remove(cell);
            _remainingByColor[c]--;
            _remaining--;

            int x = cell % Width, y = cell / Width;
            if (y > 0) Expose(cell - Width);
            if (y < Height - 1) Expose(cell + Width);
            if (x > 0) Expose(cell - 1);
            if (x < Width - 1) Expose(cell + 1);
            return true;
        }

        private void Expose(int n)
        {
            if (_present[n]) _exposedByColor[_color[n]].Add(n);
        }
    }
}
