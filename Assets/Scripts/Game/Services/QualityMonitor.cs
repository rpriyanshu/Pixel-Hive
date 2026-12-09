using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>
    /// Lite mode for older phones: on from the start on low-memory / low-core devices, or switched on when the
    /// frame rate stays under 45 fps. Lite halves particles, freezes decorative clouds and slows board
    /// uploads; gameplay is unaffected.
    /// </summary>
    public sealed class QualityMonitor
    {
        private const float Window = 3f;
        private float _elapsed;
        private int _frames;
        private int _slowWindows;

        public bool Lite { get; private set; }

        public QualityMonitor()
        {
            int mem = SystemInfo.systemMemorySize; // MB, 0 when unknown
            Lite = (mem > 0 && mem < 3000) || SystemInfo.processorCount <= 4;
            Application.targetFrameRate = 60;
            if (Lite) Debug.Log($"[Perf] Lite mode (RAM {mem} MB, {SystemInfo.processorCount} cores)");
        }

        public void Tick(float unscaledDt)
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

        public int Particles(int n) => Lite ? Mathf.Max(1, n / 2) : n;
    }
}
