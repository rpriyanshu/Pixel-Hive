using System;
using System.Collections.Generic;

namespace PixelHive.Core
{
    public sealed class SolveResult
    {
        public bool Solvable;
        /// <summary>Sequence of column taps that wins (when Solvable).</summary>
        public List<int> Moves = new List<int>();
        public int NodesExplored;
        public bool HitNodeLimit;
    }

    /// <summary>
    /// Depth-first search over column taps with memoisation. Between taps the state is settled
    /// (all possible bees dispatched), which is what a patient player gets by waiting, so any
    /// solution found here can be reproduced by hand.
    /// Used for: level validation (editor menu + CI tool), difficulty scoring, and making the Shuffle
    /// booster never deal an unwinnable layout.
    /// </summary>
    public static class Solver
    {
        public static SolveResult Solve(GameState start, int nodeLimit = 200000)
        {
            var result = new SolveResult();
            var visited = new HashSet<string>();
            var root = start.Clone();
            root.Settle();
            var path = new List<int>();
            bool ok = Dfs(root, visited, path, result, nodeLimit);
            result.Solvable = ok;
            if (ok) result.Moves = path;
            return result;
        }

        public static SolveResult Solve(LevelData level, int nodeLimit = 200000) => Solve(new GameState(level), nodeLimit);

        private static bool Dfs(GameState s, HashSet<string> visited, List<int> path, SolveResult r, int limit)
        {
            if (s.IsWon) return true;
            if (s.IsLost) return false;
            if (r.NodesExplored >= limit) { r.HitNodeLimit = true; return false; }
            if (!visited.Add(s.Key())) return false;
            r.NodesExplored++;

            foreach (int col in OrderedMoves(s))
            {
                var next = s.Clone();
                if (next.Tap(col) < 0) continue;
                next.Settle();
                path.Add(col);
                if (Dfs(next, visited, path, r, limit)) return true;
                path.RemoveAt(path.Count - 1);
            }
            return false;
        }

        /// <summary>
        /// Move ordering heuristic = how a good player thinks: first boxes that can be fully fed right now,
        /// then boxes with the most exposed pixels of their colour, never-feedable ones last.
        /// </summary>
        public static List<int> OrderedMoves(GameState s)
        {
            var moves = new List<(int col, int score)>();
            if (s.FreeSlot() < 0) return new List<int>();
            for (int c = 0; c < s.Columns.Count; c++)
            {
                var b = s.Front(c);
                if (b == null) continue;
                int exposed = s.Board.ExposedCount(b.Color);
                int score = exposed >= b.Remaining ? 100000 + exposed : exposed * 10 - b.Remaining;
                moves.Add((c, score));
            }
            moves.Sort((a, b) => b.score.CompareTo(a.score));
            var list = new List<int>(moves.Count);
            foreach (var m in moves) list.Add(m.col);
            return list;
        }

        /// <summary>
        /// Difficulty probe: plays many games with a noisy greedy policy and returns the win rate (0..1).
        /// Low win rate = punishing level.
        /// </summary>
        public static float GreedyWinRate(LevelData level, int games, int seed, float noise = 0.35f)
        {
            var rng = new Random(seed);
            int wins = 0;
            for (int g = 0; g < games; g++)
            {
                var s = new GameState(level);
                s.Settle();
                while (!s.IsWon && !s.IsLost)
                {
                    var moves = OrderedMoves(s);
                    if (moves.Count == 0) break;
                    int pick = 0;
                    while (pick < moves.Count - 1 && rng.NextDouble() < noise) pick++;
                    s.Tap(moves[pick]);
                    s.Settle();
                }
                if (s.IsWon) wins++;
            }
            return games == 0 ? 0 : (float)wins / games;
        }
    }
}
