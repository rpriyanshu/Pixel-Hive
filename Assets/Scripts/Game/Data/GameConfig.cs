using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>Gameplay tuning, editable in the GameConfig asset.</summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Pixel Hive/Game Config")]
    public sealed class GameConfig : ScriptableObject
    {
        [Header("Bees")]
        [Tooltip("Walk speed in canvas units per second.")]
        public float beeSpeed = 190f;
        public float beeSize = 52f;
        [Tooltip("Seconds between two bees leaving the same crate.")]
        public float dispatchInterval = 0.3f;
        [Tooltip("Delay before the first bee leaves a crate that just landed in a slot.")]
        public float firstBeeDelay = 0.25f;

        [Header("Input")]
        [Tooltip("Press-and-hold time before the reachable-pixel preview shows.")]
        public float holdToPreview = 0.28f;

        [Header("Boosters")]
        public int boosterStartCount = 2;
        [Tooltip("Level each booster unlocks at: Add Slot, Speed, Free Pick, Shuffle.")]
        public int[] boosterUnlockLevel = { 3, 4, 6, 8 };
        public float speedBoostSeconds = 60f;
        public float speedBoostMultiplier = 2.2f;
    }
}
