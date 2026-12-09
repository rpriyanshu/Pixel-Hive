using PixelHive.Core;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>
    /// Tap a front crate to send it to a free slot; press and hold any crate to preview which of its pixels
    /// the bees can reach right now.
    /// </summary>
    public sealed class CrateInput
    {
        private readonly LevelSession _session;
        private readonly float _holdThreshold;
        private BoxView _pressed;
        private float _pressTime = -1;
        private bool _previewing;

        public CrateInput(LevelSession session)
        {
            _session = session;
            _holdThreshold = session.Services.Config.holdToPreview;
        }

        public void Attach(BoxView view) => Ui.OnPress(view.gameObject, () => OnPress(view), () => OnRelease(view));

        public void Tick()
        {
            if (_pressed != null && !_previewing && Time.unscaledTime - _pressTime > _holdThreshold)
                BeginPreview(_pressed);
        }

        private void OnPress(BoxView v)
        {
            if (!_session.AcceptsInput) return;
            _pressed = v;
            _pressTime = Time.unscaledTime;
        }

        private void OnRelease(BoxView v)
        {
            if (_pressed != v) return;
            bool wasPreview = _previewing;
            EndPreview();
            _pressed = null;
            if (!wasPreview && _session.AcceptsInput) TryTap(v);
        }

        private void TryTap(BoxView v)
        {
            var state = _session.State;
            int col = ColumnOf(v.Box, out int depth);
            if (col < 0) return; // already slotted: tapping does nothing (holding still previews)
            if (depth > 0) { Reject(v, "Only the front crate can be picked"); return; }
            if (state.FreeSlot() < 0) { Reject(v, "All slots are busy!"); return; }
            _session.Feedback.HideHand();
            _session.Services.Haptics.Light();
            state.Tap(col);
            _session.Grid.Layout(state, _session.ViewOf, true);
        }

        private void Reject(BoxView v, string message)
        {
            _session.Services.Audio.Play(Sound.Error);
            Shake(v.Rect);
            _session.Feedback.Toast(message);
        }

        private int ColumnOf(Box box, out int depth)
        {
            var columns = _session.State.Columns;
            for (int c = 0; c < columns.Count; c++)
            {
                int i = columns[c].IndexOf(box);
                if (i >= 0) { depth = i; return c; }
            }
            depth = -1;
            return -1;
        }

        /// <summary>Uses the same exposure data as the rules, so the preview can't disagree with the game.</summary>
        private void BeginPreview(BoxView v)
        {
            _previewing = true;
            var feedback = _session.Feedback;
            if (v.Box.Mystery && !v.Box.Revealed)
            {
                feedback.Toast("Mystery crate: its colour shows when it reaches the front", 999f);
                return;
            }
            _session.Board.Highlight(v.Box.Color);
            int exposed = _session.State.Board.ExposedCount(v.Box.Color);
            string verdict = exposed >= v.Box.Remaining ? "can finish now" : exposed == 0 ? "would wait" : "would partly wait";
            feedback.Toast($"{exposed} reachable / {v.Box.Remaining} needed  ({verdict})", 999f);
            Tween.ScaleTo(v.transform, 1.08f, 0.12f);
        }

        private void EndPreview()
        {
            if (!_previewing) return;
            _previewing = false;
            _session.Board.Highlight(-1);
            _session.Feedback.HideToast();
            if (_pressed) Tween.ScaleTo(_pressed.transform, 1f, 0.12f);
        }

        private static void Shake(RectTransform t)
        {
            var basePos = t.anchoredPosition;
            Tween.Value(t, 0.3f, k =>
            {
                if (t) t.anchoredPosition = basePos + new Vector2(Mathf.Sin(k * 40f) * (1 - k) * 14f, 0);
            }, x => x, () => { if (t) t.anchoredPosition = basePos; });
        }
    }
}
