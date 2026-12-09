using System.Collections.Generic;
using PixelHive.Core;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>Tutorial hints, booster introductions, pause, and the win / lose sequence of a level.</summary>
    public sealed class LevelFlow
    {
        private static readonly Dictionary<int, string> Hints = new Dictionary<int, string>
        {
            { 1, "Tap a crate! Its bees eat matching pixels, starting from the bottom." },
            { 2, "Bees can only reach pixels touching the eaten area." },
            { 3, "Crates wait in the slots until their colour is reachable. Don't fill all 5!" },
            { 4, "Tip: press and HOLD a crate to see which pixels its bees can reach." },
        };

        private static readonly Color[] ConfettiColors =
            { Palette.Honey, Palette.Red, Palette.Blue, Palette.Green, Palette.Purple, Color.white };

        private readonly LevelSession _session;
        private readonly BoosterController _boosters;
        private readonly App _app;
        private readonly PlayerProgress _progress;

        public LevelFlow(LevelSession session, BoosterController boosters, App app)
        {
            _session = session;
            _boosters = boosters;
            _app = app;
            _progress = session.Services.Progress;
        }

        public void Begin()
        {
            var s = _session;
            if (Hints.TryGetValue(s.LevelId, out var hint)) s.Feedback.Hint(hint, 8f);
            else if (HasMystery() && _progress.TakeMysteryHint())
                s.Feedback.Hint("Mystery crates (?) show their colour when they reach the front.", 8f);

            if (s.LevelId == 1 && s.State.Front(0) != null) s.Feedback.ShowHand(s.ViewOf(s.State.Front(0)).transform.position);

            // Boosters are introduced one at a time, on the level they unlock.
            for (int i = 0; i < Boosters.Count; i++)
            {
                var type = (BoosterType)i;
                if (!_progress.IsBoosterUnlocked(type, s.LevelId) || _progress.BoosterIntroduced(type)) continue;
                _progress.MarkIntroduced(type);
                Tween.Delay(0.4f, () =>
                {
                    if (!s.IsAlive) return;
                    s.Paused = true;
                    s.Popups.Info("New booster!", $"{Boosters.Names[(int)type]}\n\n{Boosters.Blurb[(int)type]}",
                        Boosters.Colors[(int)type], () => s.Paused = false);
                });
                break;
            }
        }

        public void OpenPause()
        {
            var s = _session;
            if (s.Ended) return;
            s.Paused = true;
            s.Popups.Pause(
                onResume: () => s.Paused = false,
                onRestart: () => _app.StartLevel(s.LevelId),
                onHome: _app.ShowMenu);
        }

        public void Win()
        {
            var s = _session;
            s.Ended = true;
            s.Services.Audio.Play(Sound.Win);
            int count = s.Services.Levels.Count;
            _progress.MarkCompleted(s.LevelId);
            _progress.HighestLevel = Mathf.Min(count, s.LevelId + 1);
            int next = Mathf.Min(count, s.LevelId + 1);
            _progress.CurrentLevel = next;

            string reward = null;
            for (int k = 0; k < Boosters.Count; k++) // +1 of a rotating, already-unlocked booster
            {
                var b = (BoosterType)((s.LevelId + k) % Boosters.Count);
                if (!_progress.IsBoosterUnlocked(b, s.LevelId)) continue;
                _progress.SetBoosterCount(b, _progress.BoosterCount(b) + 1);
                reward = $"+1 {Boosters.Names[(int)b]}";
                break;
            }

            bool last = s.LevelId >= count;
            int stars = Mathf.Clamp(3 - s.BoostersUsed, 1, 3);
            s.Board.PlayWinShine();
            s.Fx.Confetti(90, ConfettiColors, s.Services.Art.square);
            Tween.Delay(1.1f, () =>
            {
                if (!s.IsAlive) return;
                s.Popups.Victory(s.Level, reward, stars,
                    onNext: () => { if (last) _app.ShowMenu(); else _app.StartLevel(next); },
                    onHome: _app.ShowMenu);
            });
        }

        public void Lose()
        {
            var s = _session;
            s.Ended = true;
            s.Services.Audio.Play(Sound.Lose);
            bool canAddSlot = s.State.ActiveSlots < GameState.MaxSlots
                              && _progress.IsBoosterUnlocked(BoosterType.AddSlot, s.LevelId)
                              && _progress.BoosterCount(BoosterType.AddSlot) > 0;
            s.Popups.Defeat(canAddSlot,
                onAddSlot: () => { s.Ended = false; _boosters.Use(BoosterType.AddSlot); },
                onRestart: () => _app.StartLevel(s.LevelId),
                onHome: _app.ShowMenu);
        }

        private bool HasMystery()
        {
            foreach (var col in _session.Level.columns)
                foreach (var b in col.boxes)
                    if (b.mystery) return true;
            return false;
        }
    }
}
