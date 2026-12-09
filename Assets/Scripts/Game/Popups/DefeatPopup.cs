using System;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    public sealed class DefeatPopup : MonoBehaviour
    {
        [SerializeField] private PopupShell _shell;
        [SerializeField] private RectTransform _bee;
        [SerializeField] private JuicyButton _addSlot;
        [SerializeField] private JuicyButton _retry;
        [SerializeField] private JuicyButton _home;

        public void Show(bool canAddSlot, Action onAddSlot, Action onRestart, Action onHome)
        {
            const float beeTop = PopupLayout.RibbonClear - 10, beeH = 190;
            const float msgTop = beeTop + beeH + 10, msgH = 190;
            float h = msgTop + msgH + 30 + PopupLayout.ButtonsHeight(canAddSlot ? 3 : 2);

            _shell.Open(860, h, "Hive is full!", Palette.Red);

            // A sad, dizzy bee.
            var bt = _bee;
            Tween.Value(bt, 2.5f, k => { if (bt) bt.localRotation = Quaternion.Euler(0, 0, 160 + Mathf.Sin(k * Mathf.PI * 4) * 12); }, x => x);

            _addSlot.gameObject.SetActive(canAddSlot);
            _addSlot.OnClick = () => { _shell.Close(); onAddSlot(); };
            _retry.OnClick = () => { _shell.Close(); onRestart(); };
            _home.OnClick = () => { _shell.Close(); onHome(); };
        }
    }
}
