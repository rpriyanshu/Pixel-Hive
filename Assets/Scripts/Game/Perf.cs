using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>
    /// Adaptive quality for older phones. "Lite" mode starts on low-memory / low-core devices and switches on
    /// automatically at runtime if the frame rate stays below 45 fps. Lite halves particle counts, freezes the
    /// decorative clouds and lowers the board's upload rate. Gameplay itself never changes.
    /// </summary>
    public static class Perf
    {
        public static bool Lite { get; private set; }

        private const float Window = 3f;
        private static float _elapsed;
        private static int _frames;
        private static int _slowWindows;

        public static void Init()
        {
            int mem = SystemInfo.systemMemorySize; // MB, 0 when unknown
            Lite = (mem > 0 && mem < 3000) || SystemInfo.processorCount <= 4;
            Application.targetFrameRate = 60;
            if (Lite) Debug.Log($"[Perf] Lite mode (RAM {mem} MB, {SystemInfo.processorCount} cores)");
        }

        /// <summary>Called once per frame by the App. Two slow windows in a row switch to Lite.</summary>
        public static void Tick(float unscaledDt)
        {
            if (Lite || unscaledDt > 0.25f) return; // ignore loading hitches
            _elapsed += unscaledDt;
            _frames++;
            if (_elapsed < Window) return;
            float fps = _frames / _elapsed;
            _elapsed = 0;
            _frames = 0;
            _slowWindows = fps < 45f ? _slowWindows + 1 : 0;
            if (_slowWindows >= 2)
            {
                Lite = true;
                Debug.Log($"[Perf] Switching to Lite mode ({fps:0} fps)");
            }
        }

        /// <summary>Scales a particle count for the current quality level.</summary>
        public static int Particles(int n) => Lite ? Mathf.Max(1, n / 2) : n;
    }
}
