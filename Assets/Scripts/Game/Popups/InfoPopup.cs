using System;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    public sealed class InfoPopup : MonoBehaviour
    {
        private const float MessageH = 260;

        [SerializeField] private PopupShell _shell;
        [SerializeField] private Text _message;
        [SerializeField] private JuicyButton _ok;

        public void Show(string title, string body, Color color, Action onOk)
        {
            float h = PopupLayout.RibbonClear + 20 + MessageH + 20 + PopupLayout.ButtonsHeight(1);
            _shell.Open(820, h, title, color);
            _message.text = body;
            _ok.OnClick = () => { _shell.Close(); onOk?.Invoke(); };
        }
    }
}
