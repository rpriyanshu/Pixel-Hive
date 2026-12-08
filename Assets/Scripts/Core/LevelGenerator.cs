using System;
using System.Collections.Generic;
using System.Linq;

namespace PixelHive.Core
{
    /// <summary>Knobs that shape a level's difficulty.</summary>
    public sealed class GenParams
    {
        public int Columns = 5;
        public int Slots = 5;
        public int MinBox = 6;
        public int MaxBox = 24;
        /// <summary>Max drift of boxes from the "ideal" order (0 = always in order). Candidates sweep 0..Disorder.</summary>
        public float Disorder = 1.5f;
        /// <summary>Chance to merge a box with a later box of the same colour (creates boxes that wait in a slot).</summary>
        public float MergeChance = 0.1f;
        public int MergeWindow = 4;
        public int MysteryBoxes = 0;
        /// <summary>Target noisy-greedy win rate; candidates closest to it are kept.</summary>
        public float TargetWinRate = 0.8f;
        public int Candidates = 40;
        public int ProbeGames = 40;
    }

    /// <summary>
    /// Builds the box grid for a picture:
    ///  1. Simulate eating the picture colour by colour to get a sequence of boxes that's always feedable.
    ///  2. Merge some same-colour boxes (boxes that must wait in a slot = slot pressure).
    ///  3. Perturb the order (disorder) and deal into columns, keeping order within each column.
    ///  4. Keep only candidates the solver can win with the given slots; pick the one whose noisy-greedy
    ///     win rate is closest to the target.
    /// </summary>
    public static class LevelGenerator
    {
        private struct SeqBox { public int Color; public int Count; }

        public static LevelData Generate(LevelData art, GenParams p, int seed, out float winRate, out int solverNodes)
        {
            var rng = new Random(seed);
            LevelData best = null;
            float bestDelta = float.MaxValue;
            winRate = 0; solverNodes = 0;

            for (int attempt = 0; attempt < p.Candidates; attempt++)
            {
                // Sweep disorder across candidates: early attempts are orderly, later ones scrambled.
                float scale = (attempt + 1f) / p.Candidates;
                var seq = BuildSequence(art, p, rng);
                seq = Merge(seq, p, rng);
                var level = Deal(art, seq, p, rng, p.Disorder * scale);

                var solve = Solver.Solve(level, 60000);
                if (!solve.Solvable) continue;

                float wr = Solver.GreedyWinRate(level, p.ProbeGames, rng.Next());
                float delta = Math.Abs(wr - p.TargetWinRate);
                if (delta < bestDelta)
                {
                    bestDelta = delta; best = level; winRate = wr; solverNodes = solve.NodesExplored;
                    if (delta < 0.04f) break;
                }
            }
            if (best == null) throw new InvalidOperationException($"No solvable layout for '{art.name}'");
            best.difficulty = (int)Math.Round((1f - winRate) * 100f);
            return best;
        }

        private static List<SeqBox> BuildSequence(LevelData art, GenParams p, Random rng)
        {
            var board = new Board(art);
            var seq = new List<SeqBox>();
            while (board.Remaining > 0)
            {
                // Weighted pick of a colour by how much of it is exposed.
                int total = 0;
                for (int c = 0; c < board.ColorCount; c++) total += board.ExposedCount(c);
                int roll = rng.Next(total), color = 0;
                for (int c = 0; c < board.ColorCount; c++)
                {
                    roll -= board.ExposedCount(c);
                    if (roll < 0) { color = c; break; }
                }

                int want = rng.Next(p.MinBox, p.MaxBox + 1);
                int left = board.RemainingOfColor(color);
                // Don't leave a crumb smaller than MinBox/2 behind; fold it into this box instead.
                if (left - want < p.MinBox / 2) want = left;

                int taken = 0;
                while (taken < want && board.ExposedCount(color) > 0)
                {
                    board.Take(board.PickTarget(color));
                    taken++;
                }
                if (taken == 0) continue;
                seq.Add(new SeqBox { Color = color, Count = taken });
            }
            return seq;
        }

        private static List<SeqBox> Merge(List<SeqBox> seq, GenParams p, Random rng)
        {
            var list = new List<SeqBox>(seq);
            for (int i = 0; i < list.Count; i++)
            {
                if (rng.NextDouble() >= p.MergeChance) continue;
                for (int j = i + 1; j < Math.Min(list.Count, i + 1 + p.MergeWindow); j++)
                {
                    if (list[j].Color != list[i].Color) continue;
                    if (list[i].Count + list[j].Count > p.MaxBox + p.MaxBox / 2) break;
                    var merged = list[i];
                    merged.Count += list[j].Count;
                    list[i] = merged;
                    list.RemoveAt(j);
                    break;
                }
            }
            return list;
        }

        private static LevelData Deal(LevelData art, List<SeqBox> seq, GenParams p, Random rng, float disorder)
        {
            // Perturb order: sort by index + random drift.
            var keyed = seq.Select((b, i) => (b: b, key: i + rng.NextDouble() * disorder * 2.0)).OrderBy(t => t.key).Select(t => t.b).ToList();

            int cols = Math.Max(1, Math.Min(p.Columns, keyed.Count));
            var columns = new List<List<BoxData>>();
            for (int c = 0; c < cols; c++) columns.Add(new List<BoxData>());

            // Deal: each next box goes to a random column among the shortest ones (keeps heights even-ish
            // while making the column a box lands in unpredictable).
            foreach (var b in keyed)
            {
                int min = columns.Min(c => c.Count);
                var candidates = Enumerable.Range(0, cols).Where(c => columns[c].Count <= min + 1).ToList();
                int col = candidates[rng.Next(candidates.Count)];
                columns[col].Add(new BoxData { color = b.Color, count = b.Count, mystery = false });
            }

            // Mystery boxes: never at the front, so the player always sees what they can tap.
            var deep = new List<BoxData>();
            foreach (var c in columns) for (int i = 1; i < c.Count; i++) deep.Add(c[i]);
            for (int m = 0; m < p.MysteryBoxes && deep.Count > 0; m++)
            {
                int k = rng.Next(deep.Count);
                deep[k].mystery = true;
                deep.RemoveAt(k);
            }

            return new LevelData
            {
                id = art.id,
                name = art.name,
                width = art.width,
                height = art.height,
                palette = art.palette,
                pixels = art.pixels,
                slots = p.Slots,
                columns = columns.Select(c => new ColumnData { boxes = c.ToArray() }).ToArray()
            };
        }
    }
}
