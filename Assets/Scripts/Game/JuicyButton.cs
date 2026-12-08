using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>
    /// Squishy glossy button (Button prefab): squashes on press, springs back with overshoot, plays a click and a
    /// light haptic. Content is an icon and/or a label in a centred row.
    /// </summary>
    public sealed class JuicyButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IPointerExitHandler
    {
        [SerializeField] private Image _body;
        [SerializeField] private HorizontalLayoutGroup _row;
        [SerializeField] private Image _icon;
        [SerializeField] private LayoutElement _iconLayout;
        [SerializeField] private Text _label;

        public Action OnClick;
        public bool Interactable = true;
        private bool _down;

        public Image Body => _body;
        public Image Icon => _icon;
        public Text Label => _label;

        /// <summary>Configures colour and content. Unused parts are deactivated so the row stays centred.</summary>
        public void Setup(string label, Color color, int fontSize, Icon? icon)
        {
            _body.color = color;
            _row.spacing = fontSize * 0.3f;

            bool hasIcon = icon.HasValue;
            _icon.gameObject.SetActive(hasIcon);
            if (hasIcon)
            {
                _icon.sprite = Art.IconSprite(icon.Value);
                _iconLayout.preferredWidth = _iconLayout.preferredHeight = fontSize * 1.2f;
            }

            bool hasLabel = !string.IsNullOrEmpty(label);
            _label.gameObject.SetActive(hasLabel);
            if (hasLabel)
            {
                _label.text = label;
                _label.fontSize = fontSize;
            }
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (!Interactable) return;
            _down = true;
            Tween.ScaleTo(transform, 0.9f, 0.08f);
        }

        public void OnPointerUp(PointerEventData e) => Release();
        public void OnPointerExit(PointerEventData e) => Release();

        private void Release()
        {
            if (!_down) return;
            _down = false;
            Tween.ScaleTo(transform, 1f, 0.3f, Tween.OutBack);
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (!Interactable) { Sfx.Play(Sfx.Kind.Error); return; }
            Sfx.Play(Sfx.Kind.Click);
            Haptics.Light();
            OnClick?.Invoke();
        }
    }
}
