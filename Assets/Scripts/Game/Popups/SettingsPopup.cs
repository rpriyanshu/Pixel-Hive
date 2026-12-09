using System;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>Audio / haptics toggles plus either the pause actions (in game) or the demo tools (menu).</summary>
    public sealed class SettingsPopup : MonoBehaviour
    {
        private const float TogglesTop = PopupLayout.RibbonClear + 10, ToggleH = 150, LabelH = 44;

        [SerializeField] private PopupShell _shell;

        [Header("Toggles")]
        [SerializeField] private JuicyButton _music;
        [SerializeField] private JuicyButton _sound;
        [SerializeField] private JuicyButton _haptics;

        [Header("In game")]
        [SerializeField] private JuicyButton _resume;
        [SerializeField] private JuicyButton _restart;
        [SerializeField] private JuicyButton _home;

        [Header("Menu")]
        [SerializeField] private JuicyButton _unlockAll;
        [SerializeField] private JuicyButton _reset;
        [SerializeField] private JuicyButton _close;

        public void ShowPause(GameServices services, Action onResume, Action onRestart, Action onHome)
        {
            Open(services, "Paused", true);
            _resume.OnClick = () => { _shell.Close(); onResume(); };
            _restart.OnClick = () => { _shell.Close(); onRestart(); };
            _home.OnClick = () => { _shell.Close(); onHome(); };
        }

        public void ShowMenu(GameServices services, Action onChanged)
        {
            Open(services, "Settings", false);
            var progress = services.Progress;
            _unlockAll.Label.text = UnlockLabel(progress);
            _unlockAll.OnClick = () =>
            {
                progress.UnlockAll = !progress.UnlockAll;
                _unlockAll.Label.text = UnlockLabel(progress);
                onChanged?.Invoke();
            };
            _reset.OnClick = () =>
            {
                progress.ResetAll();
                _reset.Label.text = "Progress reset";
                onChanged?.Invoke();
            };
            _close.OnClick = _shell.Close;
        }

        private void Open(GameServices services, string title, bool inGame)
        {
            float h = TogglesTop + ToggleH + LabelH + 40 + PopupLayout.ButtonsHeight(3);
            _shell.Open(820, h, title, Palette.HoneyDark);

            var audio = services.Audio;
            var haptics = services.Haptics;
            var art = services.Art;
            Toggle(_music, art, () => audio.MusicEnabled, v => audio.MusicEnabled = v, Icon.Music, Icon.Mute);
            Toggle(_sound, art, () => audio.SoundEnabled, v => audio.SoundEnabled = v, Icon.Sound, Icon.Mute);
            Toggle(_haptics, art, () => haptics.Enabled, v => haptics.Enabled = v, Icon.Vibrate, Icon.Close);

            foreach (var b in new[] { _resume, _restart, _home }) b.gameObject.SetActive(inGame);
            foreach (var b in new[] { _unlockAll, _reset, _close }) b.gameObject.SetActive(!inGame);
        }

        private static void Toggle(JuicyButton button, ArtLibrary art, Func<bool> get, Action<bool> set, Icon on, Icon off)
        {
            Paint(button, art, get(), on, off);
            button.OnClick = () =>
            {
                set(!get());
                Paint(button, art, get(), on, off);
            };
        }

        private static void Paint(JuicyButton button, ArtLibrary art, bool value, Icon on, Icon off)
        {
            button.Body.color = value ? Palette.Purple : Palette.Disabled;
            button.Icon.sprite = art.IconSprite(value ? on : off);
        }

        private static string UnlockLabel(PlayerProgress progress) => progress.UnlockAll ? "Demo: all levels ON" : "Demo: unlock all";
    }
}
