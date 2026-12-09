using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>
    /// Shared popup frame (Popup prefab): full-screen dim, a container that shrinks to fit small screens,
    /// the honey panel and its title ribbon. Every popup prefab is a variant of it.
    /// </summary>
    public sealed class PopupShell : MonoBehaviour
    {
        [SerializeField] private Image _dim;
        [SerializeField] private RectTransform _fit;
        [SerializeField] private Image _panel;
        [SerializeField] private Image _ribbon;
        [SerializeField] private Text _title;

        public RectTransform Panel => _panel.rectTransform;

        /// <summary>Sizes the panel for its content and animates it in.</summary>
        public RectTransform Open(float width, float height, string title, Color titleColor)
        {
            var root = ((RectTransform)transform).Fill();

            var dim = _dim;
            Tween.Value(dim, 0.2f, k => { if (dim) dim.color = new Color(0.08f, 0.05f, 0.02f, 0.6f * k); });

            Canvas.ForceUpdateCanvases();
            float scale = Mathf.Min(1f, (root.rect.height - 120f) / height, (root.rect.width - 40f) / width);
            _fit.localScale = new Vector3(scale, scale, 1f);

            var panel = Panel;
            panel.Place(0.5f, 0.5f, width, height);
            panel.anchoredPosition = new Vector2(0, -30); // room for the ribbon above

            var ribbon = _ribbon.rectTransform;
            ribbon.Place(0.5f, 1f, Mathf.Min(width * 0.82f, 760), 132);
            ribbon.anchoredPosition = new Vector2(0, 6);
            _ribbon.color = titleColor;
            _title.text = title;

            Tween.PopIn(panel, 0.4f);
            return panel;
        }

        public void Close() => Destroy(gameObject);
    }
}
