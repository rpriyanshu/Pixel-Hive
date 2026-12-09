using UnityEngine;

namespace PixelHive.Game
{
    [CreateAssetMenu(fileName = "AudioLibrary", menuName = "Pixel Hive/Audio Library")]
    public sealed class AudioLibrary : ScriptableObject
    {
        [Header("Music")]
        public AudioClip music;
        [Range(0f, 1f)] public float musicVolume = 0.32f;

        [Header("Effects")]
        [Range(0f, 1f)] public float effectsVolume = 0.75f;
        public AudioClip click;
        public AudioClip crateSlot;
        public AudioClip pixelPick;
        public AudioClip deliverChime;
        public AudioClip crateDone;
        public AudioClip levelWin;
        public AudioClip levelLose;
        public AudioClip booster;
        public AudioClip error;
        public AudioClip star;
        public AudioClip popupWhoosh;
        public AudioClip beeHome;

        public AudioClip Get(Sound sound)
        {
            switch (sound)
            {
                case Sound.Click: return click;
                case Sound.Slot: return crateSlot;
                case Sound.Pick: return pixelPick;
                case Sound.Deliver: return deliverChime;
                case Sound.BoxDone: return crateDone;
                case Sound.Win: return levelWin;
                case Sound.Lose: return levelLose;
                case Sound.Booster: return booster;
                case Sound.Error: return error;
                case Sound.Star: return star;
                case Sound.Whoosh: return popupWhoosh;
                case Sound.BeeHome: return beeHome;
                default: return null;
            }
        }
    }
}
