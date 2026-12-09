using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>
    /// Very short taps on Android. Handheld.Vibrate is a ~0.5 s buzz, far too strong for UI feedback, so this
    /// talks to the Vibrator service directly (VibrationEffect on API 26+). Effects are created once and reused.
    /// No-op in the editor and on other platforms.
    /// </summary>
    public sealed class Haptics
    {
        private const float TickMinInterval = 0.12f; // bees can land many times per second
        private float _lastTick;

        public Haptics()
        {
            // Unity only adds the VIBRATE permission when Handheld.Vibrate is referenced somewhere.
            if (_neverTrue) Handheld.Vibrate();
        }

#pragma warning disable 0649 // intentionally never assigned
        private static bool _neverTrue;
#pragma warning restore 0649

        public bool Enabled
        {
            get => PlayerPrefs.GetInt("haptics", 1) == 1;
            set => PlayerPrefs.SetInt("haptics", value ? 1 : 0);
        }

        /// <summary>Button press.</summary>
        public void Light()
        {
            if (Enabled) Vibrate(false);
        }

        /// <summary>Bee reaches the hive: lighter and rate-limited.</summary>
        public void Tick()
        {
            if (!Enabled || Time.unscaledTime - _lastTick < TickMinInterval) return;
            _lastTick = Time.unscaledTime;
            Vibrate(true);
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private bool _initialised, _available;
        private int _sdk;
        private AndroidJavaObject _vibrator, _lightEffect, _tickEffect;

        private void Init()
        {
            _initialised = true;
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                    _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
                    _sdk = version.GetStatic<int>("SDK_INT");
                _available = _vibrator != null && _vibrator.Call<bool>("hasVibrator");
                if (_available && _sdk >= 26)
                {
                    using (var effect = new AndroidJavaClass("android.os.VibrationEffect"))
                    {
                        _lightEffect = effect.CallStatic<AndroidJavaObject>("createOneShot", 14L, 90);
                        _tickEffect = effect.CallStatic<AndroidJavaObject>("createOneShot", 8L, 45);
                    }
                }
            }
            catch (System.Exception e)
            {
                _available = false;
                Debug.LogWarning("[Haptics] unavailable: " + e.Message);
            }
        }

        private void Vibrate(bool tick)
        {
            if (!_initialised) Init();
            if (!_available) return;
            try
            {
                if (_sdk >= 26) _vibrator.Call("vibrate", tick ? _tickEffect : _lightEffect);
                else _vibrator.Call("vibrate", tick ? 8L : 14L);
            }
            catch (System.Exception)
            {
                _available = false; // don't retry a broken vibrator every frame
            }
        }
#else
        private void Vibrate(bool tick) { }
#endif
    }
}
