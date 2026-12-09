using System;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>
    /// Saved progress (PlayerPrefs). Booster counts are cached and written through; views listen to
    /// <see cref="Changed"/> instead of polling.
    /// </summary>
    public sealed class PlayerProgress
    {
        private readonly GameConfig _config;
        private readonly int _levelCount;
        private readonly int[] _boostCache = { -1, -1, -1, -1 };

        public PlayerProgress(GameConfig config, int levelCount)
        {
            _config = config;
            _levelCount = levelCount;
        }

        /// <summary>Booster counts or unlock state changed.</summary>
        public event Action Changed;

        public int LevelCount => _levelCount;

        public int CurrentLevel
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt("level", 1), 1, _levelCount);
            set { PlayerPrefs.SetInt("level", value); PlayerPrefs.Save(); }
        }

        public int HighestLevel
        {
            get => PlayerPrefs.GetInt("highest", 1);
            set { PlayerPrefs.SetInt("highest", Mathf.Max(HighestLevel, value)); PlayerPrefs.Save(); }
        }

        public bool UnlockAll
        {
            get => PlayerPrefs.GetInt("unlockAll", 0) == 1;
            set { PlayerPrefs.SetInt("unlockAll", value ? 1 : 0); PlayerPrefs.Save(); Changed?.Invoke(); }
        }

        /// <summary>Real time at which the Speed booster runs out. Carries over between levels, not sessions.</summary>
        public float SpeedEndsAt { get; set; }

        public int BoosterCount(BoosterType b)
        {
            int i = (int)b;
            if (_boostCache[i] < 0) _boostCache[i] = PlayerPrefs.GetInt("boost" + i, _config.boosterStartCount);
            return _boostCache[i];
        }

        public void SetBoosterCount(BoosterType b, int n)
        {
            int i = (int)b;
            _boostCache[i] = Mathf.Max(0, n);
            PlayerPrefs.SetInt("boost" + i, _boostCache[i]);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        public int UnlockLevel(BoosterType b) => _config.boosterUnlockLevel[(int)b];

        public bool IsBoosterUnlocked(BoosterType b, int level) => UnlockAll || level >= UnlockLevel(b);

        public bool BoosterIntroduced(BoosterType b) => PlayerPrefs.GetInt("intro" + (int)b, 0) == 1;

        public void MarkIntroduced(BoosterType b) { PlayerPrefs.SetInt("intro" + (int)b, 1); PlayerPrefs.Save(); }

        public bool IsCompleted(int level) => PlayerPrefs.GetInt("done" + level, 0) == 1;

        public void MarkCompleted(int level) { PlayerPrefs.SetInt("done" + level, 1); PlayerPrefs.Save(); }

        public int CompletedCount()
        {
            int n = 0;
            for (int i = 1; i <= _levelCount; i++) if (IsCompleted(i)) n++;
            return n;
        }

        /// <summary>Shown once, the first time a level contains a mystery crate.</summary>
        public bool TakeMysteryHint()
        {
            if (PlayerPrefs.GetInt("hintMystery", 0) != 0) return false;
            PlayerPrefs.SetInt("hintMystery", 1);
            return true;
        }

        public void ResetAll()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            for (int i = 0; i < _boostCache.Length; i++) _boostCache[i] = -1;
            Changed?.Invoke();
        }
    }
}
