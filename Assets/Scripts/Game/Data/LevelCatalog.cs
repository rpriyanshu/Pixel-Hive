using PixelHive.Core;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>Ordered list of levels; level ids are 1-based positions in this list.</summary>
    [CreateAssetMenu(fileName = "LevelCatalog", menuName = "Pixel Hive/Level Catalog")]
    public sealed class LevelCatalog : ScriptableObject
    {
        [SerializeField] private LevelAsset[] _levels;

        public int Count => _levels.Length;

        public LevelData Get(int id) => _levels[id - 1].Data;

#if UNITY_EDITOR
        public void SetLevels(LevelAsset[] levels) => _levels = levels;
#endif
    }
}
