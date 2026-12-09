using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>Sprites chosen at runtime: icons that swap with state, and particle shapes.</summary>
    [CreateAssetMenu(fileName = "ArtLibrary", menuName = "Pixel Hive/Art Library")]
    public sealed class ArtLibrary : ScriptableObject
    {
        [Tooltip("Same order as the Icon enum.")]
        public Sprite[] icons;

        [Header("Particles")]
        public Sprite circle;
        public Sprite hex;
        public Sprite sparkle;
        public Sprite square;

        public Sprite IconSprite(Icon icon) => icons[(int)icon];
    }
}
