using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PixelHive.Game
{
    /// <summary>RectTransform layout shortcuts and small uGUI helpers.</summary>
    public static class Ui
    {
        public static RectTransform Anchor(this RectTransform rt, float xMin, float yMin, float xMax, float yMax, float pad = 0)
        {
            rt.anchorMin = new Vector2(xMin, yMin);
            rt.anchorMax = new Vector2(xMax, yMax);
            rt.offsetMin = new Vector2(pad, pad);
            rt.offsetMax = new Vector2(-pad, -pad);
            return rt;
        }

        public static RectTransform Fill(this RectTransform rt) => rt.Anchor(0, 0, 1, 1);

        /// <summary>Fixed-size rect centred on an anchor point.</summary>
        public static RectTransform Place(this RectTransform rt, float ax, float ay, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(ax, ay);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = Vector2.zero;
            return rt;
        }

        /// <summary>Full-width band: y = distance from the bottom edge, h = height.</summary>
        public static RectTransform BottomBand(this RectTransform rt, float y, float h, float sidePad = 0)
        {
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.sizeDelta = new Vector2(-2 * sidePad, h);
            rt.anchoredPosition = new Vector2(0, y);
            return rt;
        }

        /// <summary>Centred horizontally, top edge <paramref name="y"/> units below the parent's top.</summary>
        public static RectTransform AtTop(this RectTransform rt, float y, float w, float h, float x = 0)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x, -y);
            return rt;
        }

        private static readonly string[] NumCache = BuildNumCache(200);

        private static string[] BuildNumCache(int n)
        {
            var a = new string[n];
            for (int i = 0; i < n; i++) a[i] = i.ToString();
            return a;
        }

        /// <summary>Counters change many times a second; cached strings keep them allocation-free.</summary>
        public static string Num(int n) => n >= 0 && n < NumCache.Length ? NumCache[n] : n.ToString();

        /// <summary>Hooks click feedback into every button under <paramref name="root"/> (prefab-authored buttons).</summary>
        public static void BindButtons(Component root, UiFeedback feedback)
        {
            foreach (var b in root.GetComponentsInChildren<JuicyButton>(true)) b.Bind(feedback);
        }

        public static void OnPress(GameObject go, Action down, Action up)
        {
            // Unity's fake-null makes '??' unreliable on components.
            var trigger = go.GetComponent<EventTrigger>();
            if (trigger == null) trigger = go.AddComponent<EventTrigger>();
            var d = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            d.callback.AddListener(_ => down());
            var u = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            u.callback.AddListener(_ => up());
            trigger.triggers.Add(d);
            trigger.triggers.Add(u);
        }
    }
}
