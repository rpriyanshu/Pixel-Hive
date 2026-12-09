using System;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>Level-select tile: number when open, lock when not, star once completed.</summary>
    public sealed class LevelButton : MonoBehaviour
    {
        [SerializeField] private JuicyButton _button;
        [SerializeField] private GameObject _doneStar;

        public RectTransform Rect => (RectTransform)transform;

        public void Bind(int id, bool open, bool done, ArtLibrary art, Action onClick)
        {
            name = "L" + id;
            var color = done ? Palette.Green : open ? Palette.HoneyDark : Palette.Disabled;
            _button.Setup(open ? id.ToString() : null, color, 54, open ? null : art.IconSprite(Icon.Lock));
            _button.OnClick = onClick;
            _doneStar.SetActive(done);
        }
    }
}
