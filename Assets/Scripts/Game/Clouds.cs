using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>Spawns decorative clouds from the Cloud prefab.</summary>
    public static class Clouds
    {
        public static Image Spawn(Transform parent, Color tint)
        {
            var cloud = Object.Instantiate(PrefabLibrary.Current.cloud, parent, false);
            cloud.color = tint;
            return cloud;
        }
    }
}
