using PixelHive.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>
    /// Draws the picture into one texture (a bevelled block per cell) plus an overlay texture for the
    /// press-and-hold reachability preview. A pixel leaves the Board when its bee is dispatched but only
    /// disappears on screen when that bee arrives.
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        private const float UploadInterval = 1f / 30f;

        [SerializeField] private RectTransform _frame;
        [SerializeField] private AspectRatioFitter _frameFit;
        [SerializeField] private RawImage _image;
        [SerializeField] private AspectRatioFitter _imageFit;
        [SerializeField] private RawImage _overlayImage;
        [SerializeField] private Image _shine;

        private int _cell = 12; // texture pixels per board cell; big boards use smaller cells
        private Color32[] _clearBlock;
        private float _lastUpload;
        private QualityMonitor _quality;

        private LevelData _level;
        private Board _board;
        private Texture2D _tex, _overlayTex;
        private Color32[] _buf, _overlay;
        private Color[] _colors;
        private bool _dirty, _overlayDirty;
        private int _highlightColor = -1;
        private float _pulse;

        public void Bind(LevelData level, Board board, QualityMonitor quality)
        {
            _level = level;
            _board = board;
            _quality = quality;
            _frameFit.aspectRatio = (float)(level.width + 5) / (level.height + 5);
            _imageFit.aspectRatio = (float)level.width / level.height;

            int longest = Mathf.Max(level.width, level.height);
            _cell = longest <= 24 ? 12 : longest <= 36 ? 10 : 8;
            _clearBlock = new Color32[_cell * _cell]; // reused for every eaten pixel
            int w = level.width * _cell, h = level.height * _cell;
            _tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            _overlayTex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            _buf = new Color32[w * h];
            _overlay = new Color32[w * h];

            _colors = new Color[level.palette.Length];
            for (int i = 0; i < _colors.Length; i++) _colors[i] = Palette.Hex(level.palette[i]);

            for (int i = 0; i < level.pixels.Length; i++)
                if (level.pixels[i] >= 0) DrawCell(i, _colors[level.pixels[i]]);
            _tex.SetPixels32(_buf); // one full write here; afterwards only per-cell writes
            _tex.Apply(false);
            _buf = null;

            _image.texture = _tex;
            _overlayImage.texture = _overlayTex;
            _dirty = true;
        }

        private void DrawCell(int cell, Color c)
        {
            int x = cell % _level.width, y = cell / _level.width;
            PixelPainter.DrawCell(_buf, _tex.width, x, _level.height - 1 - y, _cell, c);
        }

        /// <summary>A bee grabbed the pixel: it vanishes from the picture.</summary>
        public void RemoveCell(int cell)
        {
            int x = cell % _level.width, y = cell / _level.width;
            _tex.SetPixels32(x * _cell, (_level.height - 1 - y) * _cell, _cell, _cell, _clearBlock);
            _dirty = true;
            if (_highlightColor >= 0) RebuildOverlay();
        }

        /// <summary>World-space centre of a cell (bees fly here).</summary>
        public Vector3 CellWorld(int cell)
        {
            int x = cell % _level.width, y = cell / _level.width;
            var corners = new Vector3[4];
            _image.rectTransform.GetWorldCorners(corners); // 0 = bottom-left, 2 = top-right
            float u = (x + 0.5f) / _level.width;
            float v = 1f - (y + 0.5f) / _level.height;
            return new Vector3(Mathf.Lerp(corners[0].x, corners[2].x, u), Mathf.Lerp(corners[0].y, corners[2].y, v), 0);
        }

        public Color ColorOf(int paletteIndex) => _colors[paletteIndex];

        /// <summary>World-space corners of the picture area: [0] bottom-left, [2] top-right.</summary>
        public void PictureCorners(Vector3[] corners) => _image.rectTransform.GetWorldCorners(corners);

        public void PlayIntro() => Tween.PopIn(_frame, 0.45f);

        /// <summary>A light band sweeps across the finished picture and the frame bounces.</summary>
        public void PlayWinShine()
        {
            var img = _shine;
            var rt = img.rectTransform;
            img.color = Color.white;
            float w = ((RectTransform)rt.parent).rect.width;
            Tween.Value(rt, 0.9f, k => { if (rt) rt.anchoredPosition = new Vector2(Mathf.Lerp(-200f, w + 200f, k), 0); },
                Tween.InOutSine, () => { if (img) img.color = new Color(1, 1, 1, 0); });
            Tween.Punch(_frame, 0.06f, 0.5f);
        }

        /// <summary>Outlines the pixels of a colour that bees can reach right now; -1 hides.</summary>
        public void Highlight(int color)
        {
            _highlightColor = color;
            _overlayImage.enabled = color >= 0;
            if (color >= 0) RebuildOverlay();
        }

        private void RebuildOverlay()
        {
            for (int i = 0; i < _overlay.Length; i++) _overlay[i] = new Color32(0, 0, 0, 0);
            int tw = _overlayTex.width;
            foreach (int cell in _board.ExposedCells(_highlightColor))
            {
                int x = cell % _level.width, y = _level.height - 1 - cell / _level.width;
                for (int py = 0; py < _cell; py++)
                    for (int px = 0; px < _cell; px++)
                    {
                        bool edge = px < 2 || py < 2 || px >= _cell - 2 || py >= _cell - 2;
                        if (edge) _overlay[(y * _cell + py) * tw + x * _cell + px] = new Color32(255, 255, 255, 255);
                    }
            }
            _overlayDirty = true;
        }

        private void Update()
        {
            // Many bees can grab pixels in one frame: upload at most 30 times a second.
            if (_dirty && Time.unscaledTime - _lastUpload >= (_quality.Lite ? UploadInterval * 1.5f : UploadInterval))
            {
                _tex.Apply(false);
                _dirty = false;
                _lastUpload = Time.unscaledTime;
            }
            if (_overlayDirty)
            {
                _overlayTex.SetPixels32(_overlay);
                _overlayTex.Apply();
                _overlayDirty = false;
            }
            if (_overlayImage.enabled)
            {
                _pulse += Time.deltaTime * 6f;
                _overlayImage.color = new Color(1, 1, 1, 0.55f + 0.45f * Mathf.Sin(_pulse));
            }
        }

        private void OnDestroy()
        {
            if (_tex) Destroy(_tex);
            if (_overlayTex) Destroy(_overlayTex);
        }
    }
}
