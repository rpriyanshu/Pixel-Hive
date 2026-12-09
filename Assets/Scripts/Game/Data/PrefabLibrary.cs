using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    [CreateAssetMenu(fileName = "PrefabLibrary", menuName = "Pixel Hive/Prefab Library")]
    public sealed class PrefabLibrary : ScriptableObject
    {
        [Header("Screens")]
        public MenuScreen menuScreen;
        public GameController gameScreen;
        public Scenery menuScenery;
        public Scenery gameScenery;

        [Header("Popups")]
        public VictoryPopup victory;
        public DefeatPopup defeat;
        public InfoPopup info;
        public SettingsPopup settings;
        public GalleryPopup gallery;
        public PicturePopup picture;
        public LevelSelectPopup levelSelect;
        public FreePickPopup freePick;

        [Header("Widgets")]
        public BoxView crate;
        public Image slot;
        public GalleryCell galleryCell;
        public LevelButton levelButton;

        [Header("Gameplay")]
        public Bee bee;
        public Image particle;
    }
}
