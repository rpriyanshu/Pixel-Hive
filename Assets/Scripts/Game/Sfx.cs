using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>
    /// Music + one-shot sound effects. Clips come from the <see cref="AudioLibrary"/> asset. One-shots
    /// round-robin over a small AudioSource pool so overlapping sounds don't cut each other off.
    /// </summary>
    public static class Sfx
    {
        public enum Kind { Click, Slot, Pick, Deliver, BoxDone, Win, Lose, Booster, Error, Star, Whoosh, BeeHome }

        private const int PoolSize = 6;
        private static readonly float[] Pentatonic = { 1f, 1.125f, 1.25f, 1.5f, 1.667f, 2f, 2.25f, 2.5f };

        private static AudioLibrary _lib;
        private static AudioSource[] _pool;
        private static int _nextSource;
        private static AudioSource _music;
        private static float _lastDeliver, _lastBeeHome;

        public static bool Enabled
        {
            get => PlayerPrefs.GetInt("sfx", 1) == 1;
            set => PlayerPrefs.SetInt("sfx", value ? 1 : 0);
        }

        public static bool MusicEnabled
        {
            get => PlayerPrefs.GetInt("music", 1) == 1;
            set
            {
                PlayerPrefs.SetInt("music", value ? 1 : 0);
                if (_music == null) return;
                if (value && !_music.isPlaying && _music.clip != null) _music.Play();
                else if (!value) _music.Stop();
            }
        }

        public static void Init(MonoBehaviour host, AudioLibrary library)
        {
            _lib = library;
            _pool = new AudioSource[PoolSize];
            for (int i = 0; i < _pool.Length; i++)
            {
                _pool[i] = host.gameObject.AddComponent<AudioSource>();
                _pool[i].playOnAwake = false;
            }

            _music = host.gameObject.AddComponent<AudioSource>();
            _music.playOnAwake = false;
            _music.loop = true;
            _music.volume = library.musicVolume;
            _music.clip = library.music;
            if (MusicEnabled && _music.clip != null) _music.Play();
        }

        public static void Play(Kind k, float pitch = 1f, float volume = 1f)
        {
            if (_pool == null || !Enabled) return;
            var clip = _lib.Get(k);
            if (clip == null) return;
            var src = _pool[_nextSource];
            _nextSource = (_nextSource + 1) % _pool.Length;
            src.pitch = pitch;
            src.PlayOneShot(clip, volume * _lib.effectsVolume);
        }

        /// <summary>Soft honey-drop as a bee gets home. Rate-limited and pitch-jittered so a swarm sounds alive, not robotic.</summary>
        public static void BeeHome()
        {
            if (Time.unscaledTime - _lastBeeHome < 0.09f) return;
            _lastBeeHome = Time.unscaledTime;
            Play(Kind.BeeHome, Random.Range(0.88f, 1.18f), 0.8f);
        }

        /// <summary>Delivery chime whose pitch climbs a pentatonic scale as the picture gets eaten.</summary>
        public static void Deliver(float progress01)
        {
            if (Time.unscaledTime - _lastDeliver < 0.045f) return; // many bees land per second
            _lastDeliver = Time.unscaledTime;
            int i = Mathf.Clamp((int)(progress01 * Pentatonic.Length), 0, Pentatonic.Length - 1);
            Play(Kind.Deliver, Pentatonic[i] * 0.75f, 0.6f);
        }
    }
}
