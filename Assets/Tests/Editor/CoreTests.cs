using System.IO;
using NUnit.Framework;
using PixelHive.Core;

namespace PixelHive.Tests
{
    /// <summary>Rule tests for the pure-C# core (Window > General > Test Runner > EditMode).</summary>
    public class CoreTests
    {
        // 3x3 picture: palette 0 = A, 1 = B.
        //   A A A
        //   A B A
        //   B B B   <- bottom row (open edge)
        private static LevelData Tiny(params int[][] columns)
        {
            var cols = new ColumnData[columns.Length];
            for (int c = 0; c < columns.Length; c++)
            {
                var boxes = new BoxData[columns[c].Length / 2];
                for (int i = 0; i < boxes.Length; i++)
                    boxes[i] = new BoxData { color = columns[c][i * 2], count = columns[c][i * 2 + 1] };
                cols[c] = new ColumnData { boxes = boxes };
            }
            return new LevelData
            {
                id = 0, name = "tiny", width = 3, height = 3,
                palette = new[] { "#FF0000", "#0000FF" },
                pixels = new[] { 0, 0, 0, 0, 1, 0, 1, 1, 1 },
                slots = 2,
                columns = cols,
            };
        }

        [Test]
        public void OnlyBottomRowIsExposedAtStart()
        {
            var b = new Board(Tiny(new[] { 0, 5, 1, 4 }));
            Assert.AreEqual(3, b.ExposedCount(1)); // bottom row B B B
            Assert.AreEqual(0, b.ExposedCount(0)); // no A touches the bottom
        }

        [Test]
        public void EatingExposesNeighbours()
        {
            var b = new Board(Tiny(new[] { 0, 5, 1, 4 }));
            b.Take(b.PickTarget(1)); // bottom-centre first (lowest row, closest to centre)
            Assert.IsFalse(b.IsPresent(7));
            Assert.IsTrue(b.IsExposed(4)); // centre B now touches the hole
        }

        [Test]
        public void BoxWaitsWhenColourUnreachable_ThenResumes()
        {
            var s = new GameState(Tiny(new[] { 0, 5 }, new[] { 1, 3, 1, 1 }));
            int slot = s.Tap(0);              // A x5: nothing of A is reachable yet
            Assert.IsFalse(s.CanDispatch(slot));
            s.Tap(1);                         // B x3 eats the bottom row
            s.Settle();
            Assert.Less(s.Slots[slot]?.Remaining ?? 0, 5); // A started eating once exposed
        }

        [Test]
        public void LoseWhenAllSlotsAreStuck()
        {
            // Two A boxes fill both slots while A is still walled off by the B row.
            var s = new GameState(Tiny(new[] { 0, 3, 1, 4 }, new[] { 0, 3 }));
            s.Tap(0);
            s.Tap(1);
            s.Settle();
            Assert.IsTrue(s.IsLost);
        }

        [Test]
        public void WinClearsBoard()
        {
            var s = new GameState(Tiny(new[] { 1, 4, 0, 5 }));
            s.Tap(0); s.Settle();
            s.Tap(0); s.Settle();
            Assert.IsTrue(s.IsWon);
        }

        [Test]
        public void SlotsDoNotCompact()
        {
            var s = new GameState(Tiny(new[] { 1, 1, 0, 5 }, new[] { 1, 3 }));
            Assert.AreEqual(0, s.Tap(0)); // B x1 -> slot 0
            Assert.AreEqual(1, s.Tap(1)); // B x3 -> slot 1
            s.Dispatch(0);                 // slot 0 finishes and frees
            Assert.IsNull(s.Slots[0]);
            Assert.IsNotNull(s.Slots[1]); // slot 1 keeps its index
        }

        [Test]
        public void ShuffleKeepsColumnHeightsAndBoxes()
        {
            var s = new GameState(Tiny(new[] { 1, 1, 0, 2, 0, 3 }, new[] { 1, 2 }));
            s.Shuffle(new System.Random(3));
            Assert.AreEqual(3, s.Columns[0].Count);
            Assert.AreEqual(1, s.Columns[1].Count);
            Assert.AreEqual(4, s.GridBoxCount());
        }

        [Test]
        public void AllShippedLevelsAreSolvableAndConsistent()
        {
            var dir = Path.Combine(UnityEngine.Application.dataPath, "../Tools/levelgen/levels");
            var files = Directory.GetFiles(dir, "level_*.json");
            Assert.AreEqual(30, files.Length);
            foreach (var f in files)
            {
                var level = UnityEngine.JsonUtility.FromJson<LevelData>(File.ReadAllText(f));
                // Box counts per colour must equal pixel counts per colour.
                var need = new int[level.palette.Length];
                foreach (var p in level.pixels) if (p >= 0) need[p]++;
                foreach (var c in level.columns) foreach (var b in c.boxes) need[b.color] -= b.count;
                foreach (var n in need) Assert.AreEqual(0, n, $"{level.name}: box counts don't match pixels");
                Assert.IsTrue(Solver.Solve(level).Solvable, $"{level.name} is not solvable");
            }
        }
    }
}
