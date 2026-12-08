using PixelHive.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>
    /// A crate of bees: colour, bee icon and remaining count. The same view instance travels from the grid
    /// into a slot (no re-creation), and only refreshes text when told to.
    /// </summary>
    public sealed class BoxView : MonoBehaviour
    {
        public Box Box { get; private set; }
        public RectTransform Rect { get; private set; }

        [SerializeField] private Image _body;
        [SerializeField] private Image _icon;
        [SerializeField] private Text _count;
        [SerializeField] private Text _zzz;
        private Color _color;
        private bool _sleeping;
        private float _zzzT;
        private int _zzzN;
        private bool _shownHidden;
        private static readonly string[] Zzz = { "z", "zz", "zzz" };

        /// <summary>Instantiates the Crate prefab and binds it to a box.</summary>
        public static BoxView Create(Transform parent, Box box, Color color, float w, float h)
        {
            var v = Instantiate(PrefabLibrary.Current.crate, parent, false);
            v.name = "Box" + box.Id;
            v.Rect = (RectTransform)v.transform;
            v.Rect.sizeDelta = new Vector2(w, h);
            v.Box = box;
            v._color = color;
            v._count.fontSize = Mathf.RoundToInt(h * 0.46f);
            v._zzz.fontSize = Mathf.RoundToInt(h * 0.28f);
            v.Refresh();
            v.enabled = false; // Update only runs while sleeping
            return v;
        }

        public void Refresh()
        {
            bool hidden = Box.Mystery && !Box.Revealed;
            _body.color = hidden ? Art.Mystery : _color;
            _icon.enabled = !hidden;
            _count.text = hidden ? "?" : Ui.Num(Box.Remaining);
            if (hidden == _shownHidden) return;
            _shownHidden = hidden;
            if (hidden) _count.rectTransform.Anchor(0f, 0.12f, 1f, 1f);
            else _count.rectTransform.Anchor(0.38f, 0.16f, 0.98f, 0.98f);
        }

        public void Reveal()
        {
            Refresh();
            Tween.Punch(transform, 0.2f, 0.3f);
        }

        /// <summary>A slotted box that can't reach any pixel of its colour dozes off (dimmed + "zzz").</summary>
        public void SetSleeping(bool sleeping)
        {
            if (_sleeping == sleeping) return;
            _sleeping = sleeping;
            enabled = sleeping;
            _zzz.enabled = sleeping;
            _body.color = sleeping ? Color.Lerp(_color, Color.gray, 0.45f) : _color;
        }

        public void SetDimmed(bool dim)
        {
            var c = (Box.Mystery && !Box.Revealed) ? Art.Mystery : _color;
            _body.color = dim ? Color.Lerp(c, new Color(0.5f, 0.45f, 0.4f), 0.55f) : c;
        }

        private void Update()
        {
            if (!_sleeping) return; // only sleeping boxes animate
            _zzzT += Time.deltaTime;
            int n = (int)(_zzzT * 2) % 3;
            if (n == _zzzN) return;
            _zzzN = n;
            _zzz.text = Zzz[n];
        }
    }
}
