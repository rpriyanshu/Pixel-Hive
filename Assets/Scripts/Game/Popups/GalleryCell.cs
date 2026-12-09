using System;
using PixelHive.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>One gallery thumbnail: the finished picture, or a lock while the level is unsolved.</summary>
    public sealed class GalleryCell : MonoBehaviour
    {
        private const float Thumb = 104;

        [SerializeField] private Image _frame;
        [SerializeField] private JuicyButton _button;
        [SerializeField] private RawImage _picture;
        [SerializeField] private GameObject _lock;
        [SerializeField] private Text _number;

        private Texture2D _texture;

        public RectTransform Rect => (RectTransform)transform;

        public void Bind(int id, LevelData level, bool done, Action onClick)
        {
            name = "G" + id;
            _number.text = id.ToString();
            _frame.color = done ? Color.white : new Color(0.75f, 0.7f, 0.65f);
            _frame.raycastTarget = done;
            _button.enabled = done;
            _picture.gameObject.SetActive(done);
            _lock.SetActive(!done);
            if (!done) return;

            _texture = PixelPainter.RenderLevel(level, 2);
            _picture.texture = _texture;
            float a = (float)level.width / level.height;
            _picture.rectTransform.Place(0.5f, 0.5f, a >= 1 ? Thumb : Thumb * a, a >= 1 ? Thumb / a : Thumb);
            _button.OnClick = onClick;
        }

        private void OnDestroy()
        {
            if (_texture) Destroy(_texture);
        }
    }
}
