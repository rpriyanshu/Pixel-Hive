using System;
using System.Collections.Generic;
using System.Text;

namespace PixelHive.Core
{
    public sealed class Box
    {
        public readonly int Id;
        public readonly int Color;
        public readonly int Count;
        public int Remaining;
        public readonly bool Mystery;
        /// <summary>Mystery boxes stay hidden until they reach the front of a column (or are slotted).</summary>
        public bool Revealed;

        public Box(int id, int color, int count, bool mystery)
        {
            Id = id; Color = color; Count = count; Remaining = count; Mystery = mystery; Revealed = !mystery;
        }

        public Box Clone() => new Box(Id, Color, Count, Mystery) { Remaining = Remaining, Revealed = Revealed };
    }

    /// <summary>
    /// Pure game rules, no Unity types. The view layer drives it in real time (one bee per slot per tick);
    /// the solver drives it instantly. Both go through exactly the same methods.
    /// </summary>
    public sealed class GameState
    {
        public const int MaxSlots = 7;

        public readonly LevelData Level;
        public readonly Board Board;
        /// <summary>Columns of the box grid. Index 0 of each list is the front (tappable) box.</summary>
        public readonly List<List<Box>> Columns;
        /// <summary>Waiting slots. Null = empty. Slots never compact: a box keeps its slot index.</summary>
        public readonly Box[] Slots;
        public int ActiveSlots { get; private set; }

        public event Action<int, Box> BoxRevealed;              // column, box
        public event Action<int, int, Box> BoxSlotted;          // column (-1 = free pick), slot, box
        public event Action<int, Box, int> BeeDispatched;       // slot, box, cell
        public event Action<int, Box> BoxCompleted;             // slot, box

        public GameState(LevelData level)
        {
            Level = level;
            Board = new Board(level);
            ActiveSlots = Math.Max(1, Math.Min(MaxSlots, level.slots));
            Slots = new Box[MaxSlots];
            Columns = new List<List<Box>>();
            int id = 0;
            foreach (var col in level.columns)
            {
                var list = new List<Box>();
                foreach (var b in col.boxes) list.Add(new Box(id++, b.color, b.count, b.mystery));
                Columns.Add(list);
            }
            foreach (var col in Columns)
                if (col.Count > 0) col[0].Revealed = true;
        }

        private GameState(GameState o)
        {
            Level = o.Level;
            Board = o.Board.Clone();
            ActiveSlots = o.ActiveSlots;
            Slots = new Box[MaxSlots];
            for (int i = 0; i < MaxSlots; i++) Slots[i] = o.Slots[i]?.Clone();
            Columns = new List<List<Box>>(o.Columns.Count);
            foreach (var col in o.Columns)
            {
                var list = new List<Box>(col.Count);
                foreach (var b in col) list.Add(b.Clone());
                Columns.Add(list);
            }
        }

        /// <summary>Deep copy without event subscribers (used by the solver and shuffle validation).</summary>
        public GameState Clone() => new GameState(this);

        // ---------------------------------------------------------------- queries

        public bool IsWon => Board.Remaining == 0;

        public int FreeSlot()
        {
            for (int i = 0; i < ActiveSlots; i++) if (Slots[i] == null) return i;
            return -1;
        }

        public int UsedSlots()
        {
            int n = 0;
            for (int i = 0; i < ActiveSlots; i++) if (Slots[i] != null) n++;
            return n;
        }

        public bool CanDispatch(int slot)
        {
            var b = Slots[slot];
            return b != null && b.Remaining > 0 && Board.ExposedCount(b.Color) > 0;
        }

        public bool AnyDispatchPossible()
        {
            for (int i = 0; i < ActiveSlots; i++) if (CanDispatch(i)) return true;
            return false;
        }

        /// <summary>Lost = every slot is taken and none of the slotted boxes can reach a pixel.</summary>
        public bool IsLost => !IsWon && FreeSlot() < 0 && !AnyDispatchPossible();

        public int GridBoxCount()
        {
            int n = 0;
            foreach (var c in Columns) n += c.Count;
            return n;
        }

        public Box Front(int column) => Columns[column].Count > 0 ? Columns[column][0] : null;

        // ---------------------------------------------------------------- actions

        /// <summary>Moves the front box of a column into the first free slot. Returns the slot or -1.</summary>
        public int Tap(int column)
        {
            if (column < 0 || column >= Columns.Count || Columns[column].Count == 0) return -1;
            return MoveToSlot(column, 0);
        }

        /// <summary>Free Pick booster: take ANY box from the grid, not just a front one.</summary>
        public int FreePick(int column, int depth)
        {
            if (column < 0 || column >= Columns.Count) return -1;
            if (depth < 0 || depth >= Columns[column].Count) return -1;
            return MoveToSlot(column, depth);
        }

        private int MoveToSlot(int column, int depth)
        {
            int slot = FreeSlot();
            if (slot < 0) return -1;
            var col = Columns[column];
            var box = col[depth];
            col.RemoveAt(depth);
            box.Revealed = true;
            Slots[slot] = box;
            BoxSlotted?.Invoke(column, slot, box);
            RevealFront(column);
            return slot;
        }

        private void RevealFront(int column)
        {
            var col = Columns[column];
            if (col.Count > 0 && !col[0].Revealed)
            {
                col[0].Revealed = true;
                BoxRevealed?.Invoke(column, col[0]);
            }
        }

        /// <summary>Sends one bee from a slot. Returns the target cell, or -1 if this box is blocked.</summary>
        public int Dispatch(int slot)
        {
            if (!CanDispatch(slot)) return -1;
            var box = Slots[slot];
            int cell = Board.PickTarget(box.Color);
            Board.Take(cell);
            box.Remaining--;
            BeeDispatched?.Invoke(slot, box, cell);
            if (box.Remaining == 0)
            {
                Slots[slot] = null;
                BoxCompleted?.Invoke(slot, box);
            }
            return cell;
        }

        /// <summary>Instantly dispatches bees round-robin until nothing can move (used by solver / tests).</summary>
        public int Settle()
        {
            int moved = 0;
            bool progress = true;
            while (progress)
            {
                progress = false;
                for (int s = 0; s < ActiveSlots; s++)
                {
                    if (Dispatch(s) >= 0) { progress = true; moved++; }
                }
            }
            return moved;
        }

        public bool AddSlot()
        {
            if (ActiveSlots >= MaxSlots) return false;
            ActiveSlots++;
            return true;
        }

        /// <summary>
        /// Shuffle booster: re-deals every box still in the grid across the columns, keeping column heights.
        /// </summary>
        public void Shuffle(Random rng)
        {
            var all = new List<Box>();
            var heights = new int[Columns.Count];
            for (int c = 0; c < Columns.Count; c++)
            {
                heights[c] = Columns[c].Count;
                all.AddRange(Columns[c]);
                Columns[c].Clear();
            }
            for (int i = all.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (all[i], all[j]) = (all[j], all[i]);
            }
            int k = 0;
            for (int c = 0; c < Columns.Count; c++)
                for (int h = 0; h < heights[c]; h++)
                {
                    var b = all[k++];
                    b.Revealed = !b.Mystery || h == 0;
                    Columns[c].Add(b);
                }
        }

        /// <summary>Canonical key of the decision-relevant state (used for solver memoisation).</summary>
        public string Key()
        {
            var sb = new StringBuilder();
            foreach (var c in Columns) sb.Append(c.Count).Append(',');
            var slotIds = new List<string>();
            for (int i = 0; i < ActiveSlots; i++)
                if (Slots[i] != null) slotIds.Add(Slots[i].Id + ":" + Slots[i].Remaining);
            slotIds.Sort(StringComparer.Ordinal);
            sb.Append('|').Append(string.Join(";", slotIds));
            return sb.ToString();
        }
    }
}
