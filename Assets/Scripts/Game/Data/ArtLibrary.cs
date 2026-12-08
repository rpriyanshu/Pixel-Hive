using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>All sprites, textures and fonts used by the UI and gameplay. Assigned on the App in the Main scene.</summary>
    [CreateAssetMenu(fileName = "ArtLibrary", menuName = "Pixel Hive/Art Library")]
    public sealed class ArtLibrary : ScriptableObject
    {
        [Header("UI (9-sliced)")]
        public Sprite button;
        public Sprite crate;
        public Sprite slot;
        public Sprite panel;
        public Sprite frame;
        public Sprite rounded12;
        public Sprite rounded30;
        public Sprite rounded36;
        public Sprite rounded40;

        [Header("Icons (same order as the Icon enum)")]
        public Sprite[] icons;

        [Header("Characters")]
        public Sprite beeBody;
        public Sprite beeWing;
        public Sprite hive;

        [Header("Effects")]
        public Sprite circle;
        public Sprite glow;
        public Sprite hex;
        public Sprite sparkle;
        public Sprite square;
        public Sprite star;
        public Sprite shine;

        [Header("Environment")]
        public Sprite cloud;
        public Sprite hills;
        public Sprite grassEdge;
        public Texture2D sky;
        public Texture2D soil;
        public Texture2D honeycomb;

        [Header("Fonts")]
        public Font font;
    }
}
