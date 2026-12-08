using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>
    /// Popup prefab: full-screen dim, a fit-to-screen container, the honey panel and its title ribbon.
    /// Content is added by <see cref="Popups"/>.
    /// </summary>
    public sealed class PopupShell : MonoBehaviour
    {
        [SerializeField] private Image _dim;
        [SerializeField] private RectTransform _fit;
        [SerializeField] private Image _panel;
        [SerializeField] private Image _ribbon;
        [SerializeField] private Text _title;

        public RectTransform Rect => (RectTransform)transform;
        public Image Dim => _dim;
        public RectTransform Fit => _fit;
        public Image Panel => _panel;
        public Image Ribbon => _ribbon;
        public Text Title => _title;
    }
}
