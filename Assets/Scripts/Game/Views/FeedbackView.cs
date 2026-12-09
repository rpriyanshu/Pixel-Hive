using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>Tutorial hint banner, toast messages and the tutorial hand.</summary>
    public sealed class FeedbackView : MonoBehaviour
    {
        [SerializeField] private GameObject _hintBanner;
        [SerializeField] private Text _hint;
        [SerializeField] private GameObject _toastBanner;
        [SerializeField] private Text _toast;
        [SerializeField] private RectTransform _hand;

        /// <summary>A tutorial line over the top of the picture; hides itself after a while.</summary>
        public void Hint(string text, float seconds)
        {
            var bg = _hintBanner;
            bg.SetActive(true);
            _hint.text = text;
            Tween.PopIn(bg.transform);
            Tween.Delay(seconds, () =>
            {
                if (!bg) return;
                Tween.ScaleTo(bg.transform, 0f, 0.25f, null, () => { if (bg) bg.SetActive(false); });
            });
        }

        public void Toast(string msg, float seconds = 1.6f)
        {
            var go = _toastBanner;
            _toast.text = msg;
            go.SetActive(true);
            Tween.Kill(go);
            Tween.Value(go, seconds, _ => { }, x => x, () => { if (go) go.SetActive(false); });
        }

        public void HideToast()
        {
            Tween.Kill(_toastBanner);
            _toastBanner.SetActive(false);
        }

        public void ShowHand(Vector3 world)
        {
            _hand.gameObject.SetActive(true);
            BobHand(world);
        }

        private void BobHand(Vector3 world)
        {
            if (!_hand || !_hand.gameObject.activeSelf) return;
            var hand = _hand;
            Tween.Value(hand, 0.9f, k =>
            {
                if (hand) hand.position = world + new Vector3(30, -60 - Mathf.Sin(k * Mathf.PI) * 30f, 0);
            }, x => x, () => BobHand(world));
        }

        public void HideHand()
        {
            if (!_hand || !_hand.gameObject.activeSelf) return;
            Tween.Kill(_hand);
            _hand.gameObject.SetActive(false);
        }
    }
}
