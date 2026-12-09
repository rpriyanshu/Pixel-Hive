using PixelHive.Core;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>One level. Created from the generator's JSON by Pixel Hive > Levels > Import.</summary>
    [CreateAssetMenu(fileName = "Level", menuName = "Pixel Hive/Level")]
    public sealed class LevelAsset : ScriptableObject
    {
        [SerializeField] private LevelData _data;

        public LevelData Data => _data;

#if UNITY_EDITOR
        public void SetData(LevelData data) => _data = data;
#endif
    }
}
