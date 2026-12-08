using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    [CreateAssetMenu(fileName = "PrefabLibrary", menuName = "Pixel Hive/Prefab Library")]
    public sealed class PrefabLibrary : ScriptableObject
    {
        public static PrefabLibrary Current { get; set; }

        public Bee bee;
        public BoxView crate;
        public JuicyButton button;
        public PopupShell popup;
        public Image slot;
        public Image particle;
        public Image cloud;
    }
}
