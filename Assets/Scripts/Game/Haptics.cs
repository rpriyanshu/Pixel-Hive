using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>
    /// Very short haptic taps (Android). Unity's Handheld.Vibrate is a long ~0.5 s buzz, far too strong for UI
    /// feedback, so this talks to Android's Vibrator directly: VibrationEffect.createOneShot on API 26+, plain
    /// vibrate(ms) below. The effect objects are created once and reused, so a tap costs one JNI call and no
    /// allocations. No-op in the editor and on other platforms.
    /// </summary>
    public static class Haptics
    {
        private const float TickMinInterval = 0.12f; // bees can land many times per second

        private static float _lastTick;

        public static bool Enabled
        {
            get => PlayerPrefs.GetInt("haptics", 1) == 1;
            set => PlayerPrefs.SetInt("haptics", value ? 1 : 0);
        }

        /// <summary>Button press: a light, crisp tap.</summary>
        public static void Light()
        {
            if (Enabled) Vibrate(false);
        }

        /// <summary>Bee reaches the hive: an even lighter tick, rate-limited.</summary>
        public static void Tick()
        {
            if (!Enabled || Time.unscaledTime - _lastTick < TickMinInterval) return;
            _lastTick = Time.unscaledTime;
            Vibrate(true);
        }

        // Unity adds the VIBRATE permission to the Android manifest only when Handheld.Vibrate is referenced.
        // This keeps that reference without ever calling it.
#pragma warning disable 0649 // intentionally never assigned
        private static bool _neverTrue;
#pragma warning restore 0649
        public static void EnsurePermission()
        {
            if (_neverTrue) Handheld.Vibrate();
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private static bool _initialised, _available;
        private static int _sdk;
        private static AndroidJavaObject _vibrator, _lightEffect, _tickEffect;

        private static void Init()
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

        private static void Vibrate(bool tick)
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
                _available = false; // never retry a broken vibrator every frame
            }
        }
#else
        private static void Vibrate(bool tick) { }
#endif
    }
}
