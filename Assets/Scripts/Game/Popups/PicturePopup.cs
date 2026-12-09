using PixelHive.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    public sealed class PicturePopup : MonoBehaviour
    {
        [SerializeField] private PopupShell _shell;
        [SerializeField] private Image _frame;
        [SerializeField] private RawImage _picture;
        [SerializeField] private JuicyButton _close;

        private Texture2D _texture;

        public void Show(LevelData level)
        {
            float aspect = (float)level.width / level.height;
            float ph = 620, pw = ph * aspect;
            if (pw > 720) { pw = 720; ph = pw / aspect; }
            float frameTop = PopupLayout.RibbonClear + 10;
            float h = frameTop + ph + 70 + 30 + PopupLayout.ButtonsHeight(1);
            _shell.Open(900, h, level.name, Palette.HoneyDark);

            _frame.rectTransform.AtTop(frameTop, pw + 70, ph + 70);
            _texture = PixelPainter.RenderLevel(level, 8);
            _picture.texture = _texture;
            _close.OnClick = _shell.Close;
        }

        private void OnDestroy()
        {
            if (_texture) Destroy(_texture);
        }
    }
}
