using UnityEngine;

namespace PixelHive.Game
{
    public enum Sound { Click, Slot, Pick, Deliver, BoxDone, Win, Lose, Booster, Error, Star, Whoosh, BeeHome }

    /// <summary>
    /// Music plus one-shot effects. One-shots round-robin over a small AudioSource pool so overlapping
    /// sounds don't cut each other off.
    /// </summary>
    public sealed class AudioPlayer
    {
        private const int PoolSize = 6;
        private static readonly float[] Pentatonic = { 1f, 1.125f, 1.25f, 1.5f, 1.667f, 2f, 2.25f, 2.5f };

        private readonly AudioLibrary _lib;
        private readonly AudioSource[] _pool = new AudioSource[PoolSize];
        private readonly AudioSource _music;
        private int _nextSource;
        private float _lastDeliver, _lastBeeHome;

        public AudioPlayer(GameObject host, AudioLibrary library)
        {
            _lib = library;
            for (int i = 0; i < _pool.Length; i++)
            {
                _pool[i] = host.AddComponent<AudioSource>();
                _pool[i].playOnAwake = false;
            }

            _music = host.AddComponent<AudioSource>();
            _music.playOnAwake = false;
            _music.loop = true;
            _music.volume = library.musicVolume;
            _music.clip = library.music;
            if (MusicEnabled && _music.clip != null) _music.Play();
        }

        public bool SoundEnabled
        {
            get => PlayerPrefs.GetInt("sfx", 1) == 1;
            set => PlayerPrefs.SetInt("sfx", value ? 1 : 0);
        }

        public bool MusicEnabled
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

        public void Play(Sound sound, float pitch = 1f, float volume = 1f)
        {
            if (!SoundEnabled) return;
            var clip = _lib.Get(sound);
            if (clip == null) return;
            var src = _pool[_nextSource];
            _nextSource = (_nextSource + 1) % _pool.Length;
            src.pitch = pitch;
            src.PlayOneShot(clip, volume * _lib.effectsVolume);
        }

        /// <summary>Rate-limited and pitch-jittered so a swarm arriving doesn't sound robotic.</summary>
        public void BeeHome()
        {
            if (Time.unscaledTime - _lastBeeHome < 0.09f) return;
            _lastBeeHome = Time.unscaledTime;
            Play(Sound.BeeHome, Random.Range(0.88f, 1.18f), 0.8f);
        }

        /// <summary>The chime climbs a pentatonic scale as the picture gets eaten.</summary>
        public void Deliver(float progress01)
        {
            if (Time.unscaledTime - _lastDeliver < 0.045f) return;
            _lastDeliver = Time.unscaledTime;
            int i = Mathf.Clamp((int)(progress01 * Pentatonic.Length), 0, Pentatonic.Length - 1);
            Play(Sound.Deliver, Pentatonic[i] * 0.75f, 0.6f);
        }
    }
}
