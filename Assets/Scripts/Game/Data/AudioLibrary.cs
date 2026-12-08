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

        public AudioClip Get(Sfx.Kind kind)
        {
            switch (kind)
            {
                case Sfx.Kind.Click: return click;
                case Sfx.Kind.Slot: return crateSlot;
                case Sfx.Kind.Pick: return pixelPick;
                case Sfx.Kind.Deliver: return deliverChime;
                case Sfx.Kind.BoxDone: return crateDone;
                case Sfx.Kind.Win: return levelWin;
                case Sfx.Kind.Lose: return levelLose;
                case Sfx.Kind.Booster: return booster;
                case Sfx.Kind.Error: return error;
                case Sfx.Kind.Star: return star;
                case Sfx.Kind.Whoosh: return popupWhoosh;
                case Sfx.Kind.BeeHome: return beeHome;
                default: return null;
            }
        }
    }
}
