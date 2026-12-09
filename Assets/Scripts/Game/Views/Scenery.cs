using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>
    /// Sky, drifting clouds and ground on the full-screen backdrop, so tall phones and tablets are filled
    /// edge to edge around the fixed-size stage.
    /// </summary>
    public sealed class Scenery : MonoBehaviour
    {
        private const float TileSize = 160f;

        [SerializeField] private RectTransform[] _clouds;
        [SerializeField] private RectTransform _hills;
        [SerializeField] private RawImage _dirt;
        [SerializeField] private RectTransform _grass;

        [Header("Clouds")]
        [SerializeField] private float _cloudSpeed = 12f;
        [SerializeField] private float _cloudSpeedStep = 5f;
        [SerializeField] private float _wrapMargin = 220f;
        [Tooltip("Hide the clouds in Lite mode instead of just freezing them.")]
        [SerializeField] private bool _hideCloudsInLite = true;

        private QualityMonitor _quality;

        private RectTransform Rect => (RectTransform)transform;

        public void Init(QualityMonitor quality)
        {
            _quality = quality;
            if (_hideCloudsInLite && quality.Lite)
                foreach (var c in _clouds) c.gameObject.SetActive(false);
        }

        /// <summary>Tiles the soil texture across whatever size the dirt rect ended up with.</summary>
        public void FitDirtTiling()
        {
            Canvas.ForceUpdateCanvases();
            var r = _dirt.rectTransform.rect;
            _dirt.uvRect = new Rect(0, 0, Rect.rect.width / TileSize, r.height / TileSize);
        }

        /// <summary>Puts the top of the ground at <paramref name="groundTop"/> (backdrop units from the bottom).</summary>
        public void SetGround(float groundTop)
        {
            Canvas.ForceUpdateCanvases();
            float fullW = Rect.rect.width;
            _hills.BottomBand(groundTop - 10, 200);
            _dirt.rectTransform.BottomBand(0, groundTop);
            _dirt.uvRect = new Rect(0, 0, fullW / TileSize, groundTop / TileSize);
            _grass.BottomBand(groundTop - 28, 56);
        }

        /// <summary>Spreads the clouds evenly across the screen width, starting below the HUD.</summary>
        public void SpreadClouds(float top)
        {
            Canvas.ForceUpdateCanvases();
            float fullW = Rect.rect.width;
            for (int i = 0; i < _clouds.Length; i++)
                _clouds[i].anchoredPosition = new Vector2(150 + i * fullW / _clouds.Length, -top - i * 90);
        }

        private void Update()
        {
            if (_quality == null || _quality.Lite) return;
            float wrap = Rect.rect.width + _wrapMargin;
            float dt = Time.deltaTime;
            for (int i = 0; i < _clouds.Length; i++)
            {
                var p = _clouds[i].anchoredPosition;
                p.x += dt * (_cloudSpeed + i * _cloudSpeedStep);
                if (p.x > wrap) p.x = -_wrapMargin;
                _clouds[i].anchoredPosition = p;
            }
        }
    }
}
