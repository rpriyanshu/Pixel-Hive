using System;
using System.Threading.Tasks;
using PixelHive.Core;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>Applies the four boosters and charges for them.</summary>
    public sealed class BoosterController
    {
        private readonly LevelSession _session;
        private readonly PlayerProgress _progress;
        private readonly GameConfig _config;
        private readonly System.Random _rng = new System.Random();

        public BoosterController(LevelSession session)
        {
            _session = session;
            _progress = session.Services.Progress;
            _config = session.Services.Config;
        }

        public float SpeedMultiplier => Time.realtimeSinceStartup < _progress.SpeedEndsAt ? _config.speedBoostMultiplier : 1f;

        public void Use(BoosterType type)
        {
            var s = _session;
            if (s.Busy || (s.Ended && type != BoosterType.AddSlot)) return;
            if (!_progress.IsBoosterUnlocked(type, s.LevelId)) { s.Feedback.Toast($"Unlocks at level {_progress.UnlockLevel(type)}"); return; }
            if (_progress.BoosterCount(type) <= 0)
            {
                s.Services.Audio.Play(Sound.Error);
                s.Feedback.Toast("None left. Win levels to earn more!");
                return;
            }

            switch (type)
            {
                case BoosterType.AddSlot:
                    if (!s.State.AddSlot()) { s.Feedback.Toast("Maximum slots reached"); return; }
                    s.Slots.Relayout(s.State.ActiveSlots, s.Layout.BoxW);
                    for (int i = 0; i < s.State.ActiveSlots; i++)
                        if (s.State.Slots[i] != null) s.Slots.Seat(s.ViewOf(s.State.Slots[i]), i, s.Layout.BoxH, false);
                    Spend(type);
                    break;

                case BoosterType.Speed:
                    _progress.SpeedEndsAt = Mathf.Max(_progress.SpeedEndsAt, Time.realtimeSinceStartup) + _config.speedBoostSeconds;
                    Spend(type);
                    break;

                case BoosterType.FreePick:
                    if (s.State.FreeSlot() < 0) { s.Feedback.Toast("Free a slot first"); return; }
                    s.Paused = true;
                    s.Popups.FreePick(s.State, s.Board, (col, depth) =>
                    {
                        s.Paused = false;
                        if (col < 0) return; // cancelled: not charged
                        s.State.FreePick(col, depth);
                        s.Grid.Layout(s.State, s.ViewOf, true);
                        Spend(type);
                    });
                    break;

                case BoosterType.Shuffle:
                    if (s.State.GridBoxCount() < 2) { s.Feedback.Toast("Nothing to shuffle"); return; }
                    ShuffleAsync();
                    break;
            }
        }

        private void Spend(BoosterType type)
        {
            _progress.SetBoosterCount(type, _progress.BoosterCount(type) - 1);
            _session.BoostersUsed++;
            _session.Services.Audio.Play(Sound.Booster);
            _session.Fx.Burst(_session.HiveWorld, Boosters.Colors[(int)type], 14, _session.Services.Art.sparkle, 700, 40, 0.7f, 0f);
        }

        /// <summary>
        /// Never deals a dead end: candidate seeds are checked by the solver on a worker thread (Core is plain
        /// C# and works on a cloned state), while the bees keep flying.
        /// </summary>
        private async void ShuffleAsync()
        {
            var s = _session;
            s.Busy = true;
            var snapshot = s.State.Clone();
            int[] seeds = new int[12];
            for (int i = 0; i < seeds.Length; i++) seeds[i] = _rng.Next();
            int chosen = seeds[0];
            try
            {
                chosen = await Task.Run(() =>
                {
                    foreach (int seed in seeds)
                    {
                        var copy = snapshot.Clone();
                        copy.Shuffle(new System.Random(seed));
                        if (Solver.Solve(copy, 6000).Solvable) return seed;
                    }
                    return seeds[0];
                });
            }
            catch (Exception e) { Debug.LogException(e); }

            s.Busy = false;
            if (!s.IsAlive || s.Ended) return; // screen closed while solving
            s.State.Shuffle(new System.Random(chosen));
            foreach (var col in s.State.Columns)
                foreach (var b in col) s.ViewOf(b).Refresh();
            s.Grid.Layout(s.State, s.ViewOf, true);
            Spend(BoosterType.Shuffle);
        }
    }
}
