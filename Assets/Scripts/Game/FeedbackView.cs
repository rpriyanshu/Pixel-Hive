using System;
using System.Collections.Generic;
using PixelHive.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>Tutorial hint banner, toast messages and the tutorial hand.</summary>
    public sealed class FeedbackView : MonoBehaviour
    {
        private Text _hint, _toast;
        private RectTransform _hand;
        private Transform _layer;

        public static FeedbackView Create(Transform popupLayer, GameLayout layout)
        {
            var go = Ui.Rect("Feedback", popupLayer).Fill();
            var v = go.gameObject.AddComponent<FeedbackView>();
            v._layer = go;

            var hintBg = Ui.Image("HintBanner", go, Color.white, Art.Panel9(), true);
            hintBg.rectTransform.BottomCenter(layout.BoardTop - 80, layout.Width - 120, 96);
            hintBg.rectTransform.sizeDelta = new Vector2(layout.Width - 100, 120);
            v._hint = Ui.Text("Hint", hintBg.transform, "", 34, Art.Ink);
            v._hint.rectTransform.Fill().offsetMin = new Vector2(20, 0);
            v._hint.rectTransform.offsetMax = new Vector2(-20, 0);
            hintBg.gameObject.SetActive(false);

            var toastBg = Ui.Image("Toast", go, new Color(0.2f, 0.11f, 0.04f, 0.92f), Art.RoundedRect(40), true);
            toastBg.rectTransform.BottomCenter(layout.SlotsY + layout.SlotH + 20, 960, 90);
            v._toast = Ui.Text("Text", toastBg.transform, "", 36, Color.white);
            v._toast.rectTransform.Fill();
            toastBg.gameObject.SetActive(false);
            return v;
        }

        /// <summary>Shows a tutorial line over the top of the picture; it hides itself after a while.</summary>
        public void Hint(string text, float seconds)
        {
            var bg = _hint.transform.parent.gameObject;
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
            var go = _toast.transform.parent.gameObject;
            _toast.text = msg;
            go.SetActive(true);
            Tween.Kill(go);
            Tween.Value(go, seconds, _ => { }, x => x, () => { if (go) go.SetActive(false); });
        }

        public void HideToast()
        {
            var go = _toast.transform.parent.gameObject;
            Tween.Kill(go);
            go.SetActive(false);
        }

        public void ShowHand(Vector3 world)
        {
            var img = Ui.Image("Hand", _layer, Color.white, Art.IconSprite(Icon.Hand));
            _hand = img.rectTransform;
            _hand.sizeDelta = new Vector2(110, 110);
            BobHand(world);
        }

        private void BobHand(Vector3 world)
        {
            if (_hand == null) return;
            var hand = _hand;
            Tween.Value(hand, 0.9f, k =>
            {
                if (hand) hand.position = world + new Vector3(30, -60 - Mathf.Sin(k * Mathf.PI) * 30f, 0);
            }, x => x, () => BobHand(world));
        }

        public void HideHand()
        {
            if (_hand == null) return;
            Tween.Kill(_hand);
            Destroy(_hand.gameObject);
            _hand = null;
        }
    }
}
