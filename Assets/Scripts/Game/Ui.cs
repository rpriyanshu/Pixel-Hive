using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>Small helpers to build uGUI hierarchies from code.</summary>
    public static class Ui
    {
        private static Font _font;

        /// <summary>Lilita One (SIL OFL, Assets/Art/Fonts) with the built-in font as fallback.</summary>
        public static Font Font
        {
            get
            {
                if (_font) return _font;
                _font = Art.Font;
                if (!_font) _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return _font;
            }
        }

        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5; // UI
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        // ------------------------------------------------------------------ layout helpers

        /// <summary>Anchors a rect to a normalised region of its parent (0..1), with optional pixel padding.</summary>
        public static RectTransform Anchor(this RectTransform rt, float xMin, float yMin, float xMax, float yMax, float pad = 0)
        {
            rt.anchorMin = new Vector2(xMin, yMin);
            rt.anchorMax = new Vector2(xMax, yMax);
            rt.offsetMin = new Vector2(pad, pad);
            rt.offsetMax = new Vector2(-pad, -pad);
            return rt;
        }

        public static RectTransform Fill(this RectTransform rt) => rt.Anchor(0, 0, 1, 1);

        /// <summary>Fixed-size rect centred at an anchor point.</summary>
        public static RectTransform Place(this RectTransform rt, float ax, float ay, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(ax, ay);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = Vector2.zero;
            return rt;
        }

        /// <summary>Full-width band anchored to the bottom: y = distance from bottom edge, h = height.</summary>
        public static RectTransform BottomBand(this RectTransform rt, float y, float h, float sidePad = 0)
        {
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.sizeDelta = new Vector2(-2 * sidePad, h);
            rt.anchoredPosition = new Vector2(0, y);
            return rt;
        }

        /// <summary>Fixed-size rect centred horizontally, bottom edge at y.</summary>
        public static RectTransform BottomCenter(this RectTransform rt, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(0, y);
            return rt;
        }

        // ------------------------------------------------------------------ widgets

        public static Image Image(string name, Transform parent, Color color, Sprite sprite = null, bool sliced = false)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            if (sliced) img.type = UnityEngine.UI.Image.Type.Sliced;
            img.raycastTarget = false;
            return img;
        }

        public static RawImage Raw(string name, Transform parent, Texture tex)
        {
            var img = Rect(name, parent).gameObject.AddComponent<RawImage>();
            img.texture = tex;
            img.raycastTarget = false;
            return img;
        }

        public static Image IconImage(Transform parent, Icon icon, Color color, float size)
        {
            var img = Image("Icon", parent, color, Art.IconSprite(icon));
            img.rectTransform.Place(0.5f, 0.5f, size, size);
            img.preserveAspect = true;
            return img;
        }

        /// <summary>Game-style text: chunky font, optional dark outline + drop shadow for readability on any colour.</summary>
        public static Text Text(string name, Transform parent, string value, int size, Color color,
            TextAnchor align = TextAnchor.MiddleCenter, bool outline = false)
        {
            var rt = Rect(name, parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font;
            t.text = value;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            if (outline)
            {
                var o = rt.gameObject.AddComponent<Outline>();
                o.effectColor = new Color(0.16f, 0.09f, 0.04f, 0.85f);
                o.effectDistance = new Vector2(3f, -3f);
                var s = rt.gameObject.AddComponent<Shadow>();
                s.effectColor = new Color(0.16f, 0.09f, 0.04f, 0.6f);
                s.effectDistance = new Vector2(0f, -5f);
            }
            return t;
        }

        /// <summary>
        /// Glossy 3D button from the Button prefab: text, icon, or icon + text, centred as a group.
        /// </summary>
        public static JuicyButton Button(string name, Transform parent, string label, Color color, Action onClick,
            int fontSize = 48, Icon? icon = null)
        {
            var btn = UnityEngine.Object.Instantiate(PrefabLibrary.Current.button, parent, false);
            btn.name = name;
            btn.OnClick = onClick;
            btn.Setup(label, color, fontSize, icon);
            return btn;
        }

        /// <summary>Full-screen dim layer that blocks input behind popups (fades in).</summary>
        public static Image Dim(Transform parent, float alpha = 0.6f)
        {
            var img = Image("Dim", parent, new Color(0.08f, 0.05f, 0.02f, 0f));
            img.rectTransform.Fill();
            // Extend past the safe area so letterbox / notch / tablet side areas are dimmed too.
            img.rectTransform.offsetMin = new Vector2(-4000, -4000);
            img.rectTransform.offsetMax = new Vector2(4000, 4000);
            img.raycastTarget = true;
            Tween.Value(img, 0.2f, k => { if (img) img.color = new Color(0.08f, 0.05f, 0.02f, alpha * k); });
            return img;
        }

        /// <summary>The icon image inside a button made by <see cref="Button"/>.</summary>
        public static Image ButtonIcon(JuicyButton button) => button.Icon;

        public static T Add<T>(this Component c) where T : Component => c.gameObject.AddComponent<T>();

        private static readonly string[] NumCache = BuildNumCache(200);
        private static string[] BuildNumCache(int n)
        {
            var a = new string[n];
            for (int i = 0; i < n; i++) a[i] = i.ToString();
            return a;
        }

        /// <summary>Allocation-free int to string for counters (counts change many times per second).</summary>
        public static string Num(int n) => n >= 0 && n < NumCache.Length ? NumCache[n] : n.ToString();

        /// <summary>Adds pointer down/up callbacks (used for press-and-hold previews).</summary>
        public static void OnPress(GameObject go, Action down, Action up)
        {
            // Note: no '??' here: Unity's fake-null objects make null-coalescing unreliable on components.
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
