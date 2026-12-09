using System;
using PixelHive.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    public sealed class VictoryPopup : MonoBehaviour
    {
        [SerializeField] private PopupShell _shell;
        [SerializeField] private Image[] _stars = new Image[3];
        [SerializeField] private Image _frame;
        [SerializeField] private RawImage _picture;
        [SerializeField] private Text _name;
        [SerializeField] private Image _reward;
        [SerializeField] private Text _rewardText;
        [SerializeField] private JuicyButton _next;
        [SerializeField] private JuicyButton _home;

        private Texture2D _texture;

        public void Show(LevelData level, string reward, int stars, AudioPlayer audio, Action onNext, Action onHome)
        {
            float aspect = (float)level.width / level.height;
            float ph = 400, pw = ph * aspect;
            if (pw > 520) { pw = 520; ph = pw / aspect; }
            float frameH = ph + 70;

            const float starsTop = PopupLayout.RibbonClear, starsH = 170;
            float frameTop = starsTop + starsH + 20;
            float nameTop = frameTop + frameH + 24;
            float rewardTop = nameTop + 56;
            float contentBottom = rewardTop + (reward != null ? 70 : 0) + 30;
            float h = contentBottom + PopupLayout.ButtonsHeight(2);

            _shell.Open(860, h, "Level Complete!", Palette.Green);

            // Stars pop in one by one: earned ones gold, the rest dim.
            for (int i = 0; i < _stars.Length; i++)
            {
                var star = _stars[i];
                bool earned = i < stars;
                star.color = earned ? Color.white : new Color(0.3f, 0.25f, 0.2f, 0.35f);
                float size = i == 1 ? 170 : 130;
                star.rectTransform.AtTop(starsTop + (i == 1 ? 0 : 30), size, size, (i - 1) * 165);
                var st = star.transform;
                st.localScale = Vector3.zero;
                float pitch = 1f + 0.12f * i;
                Tween.Delay(0.35f + i * 0.25f, () =>
                {
                    if (!st) return;
                    Tween.PopIn(st, 0.4f);
                    if (earned) audio.Play(Sound.Star, pitch);
                });
            }

            _frame.rectTransform.AtTop(frameTop, pw + 70, frameH);
            _texture = PixelPainter.RenderLevel(level, 6);
            _picture.texture = _texture;
            Tween.PopIn(_frame.transform, 0.6f);

            _name.text = $"\"{level.name}\" added to your Gallery";
            _name.rectTransform.AtTop(nameTop, 780, 48);

            _reward.gameObject.SetActive(reward != null);
            if (reward != null)
            {
                _reward.rectTransform.AtTop(rewardTop, 380, 64);
                _rewardText.text = reward;
                Tween.Punch(_reward.transform, 0.3f, 0.5f);
            }

            _next.OnClick = () => { _shell.Close(); onNext(); };
            _home.OnClick = () => { _shell.Close(); onHome(); };
        }

        private void OnDestroy()
        {
            if (_texture) Destroy(_texture);
        }
    }
}
