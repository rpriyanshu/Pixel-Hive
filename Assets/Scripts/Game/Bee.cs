using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>
    /// One pooled bee. Like the ants of the reference game it marches in single file: out of its slot, up the
    /// side lane of the picture frame, into the eaten cave to its pixel, then straight back down to the hive.
    /// Constant speed along a fixed 4-point route (no allocations), wings flap, body leans into turns.
    /// </summary>
    public sealed class Bee : MonoBehaviour
    {
        private const int MaxPoints = 4;

        [SerializeField] private RectTransform _wingBack;
        [SerializeField] private RectTransform _wingFront;
        [SerializeField] private Image _cargo;

        private RectTransform _rt;
        private readonly Vector3[] _route = new Vector3[MaxPoints];
        private int _count, _seg;
        private float _segT, _segLen;
        private bool _carrying;
        private int _cell;
        private Vector3 _hive;
        private float _flap, _angle;
        private Swarm _swarm;

        public bool Busy { get; private set; }

        /// <summary>Global walk speed multiplier (Speed booster, 0 while paused). Set by the controller.</summary>
        public static float SpeedMultiplier = 1f;

        /// <summary>Base speed in canvas units per second (bees are deliberately unhurried, ant-like). From GameConfig.</summary>
        public static float BaseSpeed => GameConfig.Current.beeSpeed;

        /// <summary>Instantiates the Bee prefab (inactive until launched).</summary>
        public static Bee Create(Transform parent)
        {
            var bee = Instantiate(PrefabLibrary.Current.bee, parent, false);
            bee._rt = (RectTransform)bee.transform;
            bee.gameObject.SetActive(false);
            return bee;
        }

        /// <param name="route">Outbound route: slot, lane bottom, lane top, pixel.</param>
        public void Launch(Vector3 slot, Vector3 laneBottom, Vector3 laneTop, Vector3 pixel, Vector3 hive, Color cargo, int cell, Swarm swarm)
        {
            Busy = true;
            gameObject.SetActive(true);
            _route[0] = slot; _route[1] = laneBottom; _route[2] = laneTop; _route[3] = pixel;
            _count = 4;
            _hive = hive;
            _cell = cell;
            _swarm = swarm;
            _carrying = false;
            _cargo.color = cargo;
            _cargo.enabled = false;
            _flap = Random.value * 10f;
            _rt.position = slot;
            StartSegment(0);
        }

        private void StartSegment(int seg)
        {
            _seg = seg;
            _segT = 0;
            _segLen = Mathf.Max(1f, Vector3.Distance(_route[seg], _route[seg + 1]));
        }

        private void Update()
        {
            float scale = _swarm.WorldScale;
            float step = BaseSpeed * scale * SpeedMultiplier * Time.deltaTime;
            _segT += step / _segLen;

            while (_segT >= 1f)
            {
                float overflow = (_segT - 1f) * _segLen;
                if (_seg + 2 < _count) { StartSegment(_seg + 1); _segT = overflow / _segLen; continue; }
                if (!_carrying) { Grab(); return; }
                Busy = false;
                gameObject.SetActive(false);
                _swarm.Delivered(this);
                return;
            }

            var a = _route[_seg];
            var b = _route[_seg + 1];
            var p = Vector3.LerpUnclamped(a, b, _segT);

            // Face the direction of travel; lean smoothly instead of snapping.
            float dx = b.x - a.x, dy = b.y - a.y;
            bool left = dx < -0.5f;
            float target = Mathf.Atan2(dy, left ? -dx : dx) * Mathf.Rad2Deg * 0.55f;
            _angle = Mathf.Lerp(_angle, target, Time.deltaTime * 10f);
            _rt.localRotation = Quaternion.Euler(0, 0, left ? -_angle : _angle);
            _rt.localScale = left ? new Vector3(-1, 1, 1) : Vector3.one;

            _flap += Time.deltaTime * 38f * Mathf.Max(0.2f, SpeedMultiplier);
            float f = 0.35f + 0.65f * Mathf.Abs(Mathf.Sin(_flap));
            _wingFront.localScale = new Vector3(1, f, 1);
            _wingBack.localScale = new Vector3(0.9f, 1.35f - f, 1);

            _rt.position = new Vector3(p.x, p.y + Mathf.Sin(_flap * 0.25f) * 2.5f * scale, 0);
        }

        private void Grab()
        {
            _carrying = true;
            _cargo.enabled = true;
            _swarm.Grabbed(_cell, _route[3]);
            // Return leg: dive from the pixel back to the hive in two segments (drop below the picture first).
            var pixel = _route[3];
            _route[0] = pixel;
            _route[1] = new Vector3(Mathf.Lerp(pixel.x, _hive.x, 0.35f), Mathf.Min(pixel.y, _route[2].y) - 30f * _swarm.WorldScale, 0);
            _route[2] = _hive;
            _count = 3;
            StartSegment(0);
        }
    }
}
