using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>Squashes on press, springs back with overshoot; icon and/or label sit centred in a row.</summary>
    public sealed class JuicyButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IPointerExitHandler
    {
        [SerializeField] private Image _body;
        [SerializeField] private HorizontalLayoutGroup _row;
        [SerializeField] private Image _icon;
        [SerializeField] private LayoutElement _iconLayout;
        [SerializeField] private Text _label;

        private UiFeedback _feedback;
        private bool _down;

        public Action OnClick;

        public Image Body => _body;
        public Image Icon => _icon;
        public Text Label => _label;

        public void Bind(UiFeedback feedback) => _feedback = feedback;

        /// <summary>Unused parts are switched off so the row stays centred.</summary>
        public void Setup(string label, Color color, int fontSize, Sprite icon)
        {
            _body.color = color;
            _row.spacing = fontSize * 0.3f;

            bool hasIcon = icon != null;
            _icon.gameObject.SetActive(hasIcon);
            if (hasIcon)
            {
                _icon.sprite = icon;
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
            _feedback?.Click();
            OnClick?.Invoke();
        }
    }
}
