using System;
using System.Collections.Generic;
using PixelHive.Core;
using UnityEngine;

namespace PixelHive.Game
{
    public enum BoosterType { AddSlot = 0, Speed = 1, FreePick = 2, Shuffle = 3 }

    /// <summary>Booster metadata: the level it unlocks at (introduced one at a time) and its tutorial blurb.</summary>
    public static class Boosters
    {
        public static readonly string[] Names = { "Add Slot", "Speed", "Free Pick", "Shuffle" };
        public static int[] UnlockLevel => GameConfig.Current.boosterUnlockLevel;
        public static readonly string[] Blurb =
        {
            "Adds one more waiting slot for this level.",
            "Bees fly twice as fast for 60 seconds.",
            "See every box and take ANY one, not just the front.",
            "Re-deals the box grid (always into a layout you can still win).",
        };
        public static readonly Color[] Colors =
        {
            Art.Hex("#4CC35A"), Art.Hex("#4A9BEA"), Art.Hex("#FF8A3D"), Art.Hex("#B36BE6"),
        };
        public static int StartCount => GameConfig.Current.boosterStartCount;
        public static float SpeedDuration => GameConfig.Current.speedBoostSeconds;
        public static float SpeedMultiplier => GameConfig.Current.speedBoostMultiplier;
    }

    /// <summary>
    /// Persistent progress (PlayerPrefs). Values are cached in memory and written through, so UI can read them
    /// freely; views subscribe to <see cref="Changed"/> instead of polling.
    /// </summary>
    public static class Progress
    {
        /// <summary>Raised whenever booster counts or unlock state change.</summary>
        public static event Action Changed;

        private static readonly int[] BoostCache = { -1, -1, -1, -1 };

        public static int CurrentLevel
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt("level", 1), 1, LevelRepository.Count);
            set { PlayerPrefs.SetInt("level", value); PlayerPrefs.Save(); }
        }

        public static int HighestLevel
        {
            get => PlayerPrefs.GetInt("highest", 1);
            set { PlayerPrefs.SetInt("highest", Mathf.Max(HighestLevel, value)); PlayerPrefs.Save(); }
        }

        public static bool UnlockAll
        {
            get => PlayerPrefs.GetInt("unlockAll", 0) == 1;
            set { PlayerPrefs.SetInt("unlockAll", value ? 1 : 0); PlayerPrefs.Save(); Changed?.Invoke(); }
        }

        public static int BoosterCount(BoosterType b)
        {
            int i = (int)b;
            if (BoostCache[i] < 0) BoostCache[i] = PlayerPrefs.GetInt("boost" + i, Boosters.StartCount);
            return BoostCache[i];
        }

        public static void SetBoosterCount(BoosterType b, int n)
        {
            int i = (int)b;
            BoostCache[i] = Mathf.Max(0, n);
            PlayerPrefs.SetInt("boost" + i, BoostCache[i]);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        public static bool BoosterIntroduced(BoosterType b) => PlayerPrefs.GetInt("intro" + (int)b, 0) == 1;
        public static void MarkIntroduced(BoosterType b) { PlayerPrefs.SetInt("intro" + (int)b, 1); PlayerPrefs.Save(); }

        public static bool IsBoosterUnlocked(BoosterType b, int level) => UnlockAll || level >= Boosters.UnlockLevel[(int)b];

        /// <summary>Real-time end of the Speed booster (persists across levels like the reference game).</summary>
        public static float SpeedEndsAt;

        public static bool IsCompleted(int level) => PlayerPrefs.GetInt("done" + level, 0) == 1;
        public static void MarkCompleted(int level) { PlayerPrefs.SetInt("done" + level, 1); PlayerPrefs.Save(); }

        public static int CompletedCount()
        {
            int n = 0;
            for (int i = 1; i <= LevelRepository.Count; i++) if (IsCompleted(i)) n++;
            return n;
        }

        public static void ResetAll()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            for (int i = 0; i < BoostCache.Length; i++) BoostCache[i] = -1;
            Changed?.Invoke();
        }
    }

    public static class LevelRepository
    {
        public const int Count = 30;
        private static readonly Dictionary<int, LevelData> Cache = new Dictionary<int, LevelData>();

        public static LevelData Load(int id)
        {
            if (Cache.TryGetValue(id, out var l)) return l;
            var ta = Resources.Load<TextAsset>($"Levels/level_{id:00}");
            if (ta == null) { Debug.LogError($"Missing level {id}"); return null; }
            l = JsonUtility.FromJson<LevelData>(ta.text);
            Cache[id] = l;
            return l;
        }

        /// <summary>Renders a level's finished picture (used by the Gallery and the victory screen).</summary>
        public static Texture2D Picture(LevelData l, int cell = 6)
        {
            var tex = new Texture2D(l.width * cell, l.height * cell, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            var buf = new Color32[tex.width * tex.height];
            var colors = new Color[l.palette.Length];
            for (int i = 0; i < colors.Length; i++) colors[i] = Art.Hex(l.palette[i]);
            for (int y = 0; y < l.height; y++)
                for (int x = 0; x < l.width; x++)
                {
                    int c = l.pixels[y * l.width + x];
                    if (c < 0) continue;
                    Art.DrawCell(buf, tex.width, x, l.height - 1 - y, cell, colors[c]);
                }
            tex.SetPixels32(buf);
            tex.Apply();
            return tex;
        }
    }
}
