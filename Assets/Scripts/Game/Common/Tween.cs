using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>Minimal coroutine tweening (no third-party dependency).</summary>
    public sealed class Tween : MonoBehaviour
    {
        private static Tween _runner;
        private readonly Dictionary<object, Coroutine> _byKey = new Dictionary<object, Coroutine>();

        private static Tween Runner
        {
            get
            {
                if (_runner == null)
                {
                    var go = new GameObject("Tween");
                    DontDestroyOnLoad(go);
                    _runner = go.AddComponent<Tween>();
                }
                return _runner;
            }
        }

        public static float OutBack(float t) { const float s = 1.70158f; t -= 1; return t * t * ((s + 1) * t + s) + 1; }
        public static float InBack(float t) { const float s = 1.70158f; return t * t * ((s + 1) * t - s); }
        public static float OutCubic(float t) { t -= 1; return t * t * t + 1; }
        public static float InOutSine(float t) => -(Mathf.Cos(Mathf.PI * t) - 1) / 2;

        /// <summary>Runs step(eased t) over duration. A new tween with the same key cancels the previous one.</summary>
        public static void Value(object key, float duration, Action<float> step, Func<float, float> ease = null, Action done = null)
        {
            var r = Runner;
            if (key != null && r._byKey.TryGetValue(key, out var old) && old != null) r.StopCoroutine(old);
            var co = r.StartCoroutine(r.Run(key, duration, step, ease ?? OutCubic, done));
            if (key != null) r._byKey[key] = co;
        }

        private IEnumerator Run(object key, float duration, Action<float> step, Func<float, float> ease, Action done)
        {
            float t = 0;
            while (t < duration)
            {
                if (key is UnityEngine.Object o && o == null) yield break; // target destroyed
                step(ease(Mathf.Clamp01(t / duration)));
                yield return null;
                t += Time.deltaTime;
            }
            if (key is UnityEngine.Object o2 && o2 == null) yield break;
            step(1f);
            if (key != null) _byKey.Remove(key);
            done?.Invoke();
        }

        public static void Delay(float seconds, Action action) => Runner.StartCoroutine(Runner.DelayCo(seconds, action));

        private IEnumerator DelayCo(float s, Action a)
        {
            yield return new WaitForSeconds(s);
            a?.Invoke();
        }

        public static void Kill(object key)
        {
            if (_runner == null || key == null) return;
            if (_runner._byKey.TryGetValue(key, out var co) && co != null) _runner.StopCoroutine(co);
            _runner._byKey.Remove(key);
        }

        // -------------------------------------------------------------- shortcuts

        public static void MoveTo(Transform t, Vector3 to, float duration, Func<float, float> ease = null, Action done = null)
        {
            var from = t.position;
            Value(t, duration, k => { if (t) t.position = Vector3.LerpUnclamped(from, to, k); }, ease, done);
        }

        public static void ScaleTo(Transform t, float to, float duration, Func<float, float> ease = null, Action done = null)
        {
            var from = t.localScale;
            Value((t, "s"), duration, k => { if (t) t.localScale = Vector3.LerpUnclamped(from, Vector3.one * to, k); }, ease, done);
        }

        public static void PopIn(Transform t, float duration = 0.35f)
        {
            t.localScale = Vector3.one * 0.2f;
            ScaleTo(t, 1f, duration, OutBack);
        }

        public static void Punch(Transform t, float amount = 0.12f, float duration = 0.22f)
        {
            Value((t, "p"), duration, k =>
            {
                if (!t) return;
                float s = 1f + Mathf.Sin(k * Mathf.PI) * amount;
                t.localScale = new Vector3(s, 1f + (s - 1f) * -0.6f + Mathf.Sin(k * Mathf.PI) * amount * 0.4f, 1f);
            }, x => x, () => { if (t) t.localScale = Vector3.one; });
        }

        public static void Fade(CanvasGroup g, float to, float duration, Action done = null)
        {
            float from = g.alpha;
            Value(g, duration, k => { if (g) g.alpha = Mathf.Lerp(from, to, k); }, x => x, done);
        }
    }
}
