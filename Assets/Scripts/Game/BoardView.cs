using PixelHive.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>
    /// Renders the picture into one texture (each cell = a bevelled block), plus a second overlay texture
    /// used to highlight the pixels a colour can currently reach (press-and-hold preview).
    /// Visual state lags the logic on purpose: a pixel is removed from the Board when a bee is dispatched,
    /// but it only disappears on screen when that bee actually arrives and grabs it.
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        /// <summary>Texture pixels per board cell: big boards use smaller cells to keep the texture (and its uploads) small.</summary>
        private int Cell = 12;
        private const float UploadInterval = 1f / 30f;
        private Color32[] _clearBlock;
        private float _lastUpload;

        private LevelData _level;
        private Board _board;
        private Texture2D _tex, _overlayTex;
        private Color32[] _buf, _overlay;
        private Color[] _colors;
        private RawImage _image, _overlayImage;
        private bool _dirty, _overlayDirty;
        private int _highlightColor = -1;
        private RectTransform _frame, _shine;
        private float _pulse;

        public RectTransform Rect => (RectTransform)_image.transform;

        public static BoardView Create(Transform parent, LevelData level, Board board)
        {
            var root = Ui.Rect("Board", parent);
            var v = root.gameObject.AddComponent<BoardView>();
            v.Build(root, level, board);
            return v;
        }

        private void Build(RectTransform root, LevelData level, Board board)
        {
            _level = level;
            _board = board;
            root.Fill();

            // Honey-wood frame behind the picture (9-sliced, cream centre).
            var frame = Ui.Image("Frame", root, Color.white, Art.Frame(), true);
            var frameFit = frame.gameObject.AddComponent<AspectRatioFitter>();
            frameFit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            frameFit.aspectRatio = (float)(level.width + 5) / (level.height + 5);
            var shadow = frame.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.35f, 0.2f, 0.05f, 0.4f);
            shadow.effectDistance = new Vector2(0, -12);
            _frame = frame.rectTransform;

            var inner = Ui.Rect("Inner", frame.transform).Fill();
            inner.offsetMin = new Vector2(34, 32);
            inner.offsetMax = new Vector2(-34, -36);
            inner.gameObject.AddComponent<RectMask2D>(); // clips the shine sweep

            int longest = Mathf.Max(level.width, level.height);
            Cell = longest <= 24 ? 12 : longest <= 36 ? 10 : 8;
            _clearBlock = new Color32[Cell * Cell]; // reused for every eaten pixel (no allocations)
            int w = level.width * Cell, h = level.height * Cell;
            _tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            _overlayTex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            _buf = new Color32[w * h];
            _overlay = new Color32[w * h];

            _colors = new Color[level.palette.Length];
            for (int i = 0; i < _colors.Length; i++) _colors[i] = Art.Hex(level.palette[i]);

            for (int i = 0; i < level.pixels.Length; i++)
                if (level.pixels[i] >= 0) DrawCell(i, _colors[level.pixels[i]]);
            _tex.SetPixels32(_buf); // one full write at build time; afterwards only per-cell writes
            _tex.Apply(false);
            _buf = null;

            _image = Ui.Rect("Pixels", inner).gameObject.AddComponent<RawImage>();
            var picFit = _image.gameObject.AddComponent<AspectRatioFitter>(); // exact cell aspect inside the frame
            picFit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            picFit.aspectRatio = (float)level.width / level.height;
            _image.texture = _tex;
            _image.raycastTarget = false;

            _overlayImage = Ui.Rect("Highlight", _image.transform).gameObject.AddComponent<RawImage>();
            _overlayImage.rectTransform.Fill();
            _overlayImage.texture = _overlayTex;
            _overlayImage.raycastTarget = false;
            _overlayImage.enabled = false;

            _shine = Ui.Image("Shine", inner, new Color(1, 1, 1, 0f), Art.ShineBand()).rectTransform;
            _shine.anchorMin = new Vector2(0, -0.5f);
            _shine.anchorMax = new Vector2(0, 1.5f);
            _shine.sizeDelta = new Vector2(160, 0);
            _shine.localRotation = Quaternion.Euler(0, 0, -20);

            _dirty = true;
        }

        private void DrawCell(int cell, Color c)
        {
            int x = cell % _level.width, y = cell / _level.width;
            Art.DrawCell(_buf, _tex.width, x, _level.height - 1 - y, Cell, c);
        }

        /// <summary>Called when a bee grabs the pixel: it vanishes from the picture.</summary>
        public void RemoveCell(int cell)
        {
            int x = cell % _level.width, y = cell / _level.width;
            // Write just this cell's block into the texture, not the whole buffer.
            _tex.SetPixels32(x * Cell, (_level.height - 1 - y) * Cell, Cell, Cell, _clearBlock);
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

        public float CellWorldSize()
        {
            var corners = new Vector3[4];
            _image.rectTransform.GetWorldCorners(corners);
            return (corners[2].x - corners[0].x) / _level.width;
        }

        public Color ColorOf(int paletteIndex) => _colors[paletteIndex];

        public RectTransform FrameRect => _frame;

        /// <summary>World-space corners of the picture area: [0] bottom-left, [2] top-right.</summary>
        public void PictureCorners(Vector3[] corners) => _image.rectTransform.GetWorldCorners(corners);

        /// <summary>Level start: frame pops in.</summary>
        public void PlayIntro() => Tween.PopIn(_frame, 0.45f);

        /// <summary>Level complete: a light band sweeps across the finished picture and the frame bounces.</summary>
        public void PlayWinShine()
        {
            var img = _shine.GetComponent<Image>();
            img.color = Color.white;
            float w = ((RectTransform)_shine.parent).rect.width;
            Tween.Value(_shine, 0.9f, k => { if (_shine) _shine.anchoredPosition = new Vector2(Mathf.Lerp(-200f, w + 200f, k), 0); },
                Tween.InOutSine, () => { if (img) img.color = new Color(1, 1, 1, 0); });
            Tween.Punch(_frame, 0.06f, 0.5f);
        }

        // ---------------------------------------------------------------- highlight (design improvement)

        /// <summary>Shows which pixels of a colour bees can reach right now. -1 hides.</summary>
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
                for (int py = 0; py < Cell; py++)
                    for (int px = 0; px < Cell; px++)
                    {
                        bool edge = px < 2 || py < 2 || px >= Cell - 2 || py >= Cell - 2;
                        if (edge) _overlay[(y * Cell + py) * tw + x * Cell + px] = new Color32(255, 255, 255, 255);
                    }
            }
            _overlayDirty = true;
        }

        private void Update()
        {
            // Batch GPU uploads: many bees can grab pixels in one frame; upload at most 30 times a second.
            if (_dirty && Time.unscaledTime - _lastUpload >= (Perf.Lite ? UploadInterval * 1.5f : UploadInterval))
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
