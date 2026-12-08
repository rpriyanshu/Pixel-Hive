using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>
    /// Lightweight UI particle system: one pooled layer, structure-of-arrays state, a single Update loop and
    /// zero allocations per burst. Used for pixel crumbs, hive sparkles, crate bursts and victory confetti.
    /// </summary>
    public sealed class Fx : MonoBehaviour
    {
        private const int Capacity = 240;

        private RectTransform _layer;
        private RectTransform[] _rt;
        private Image[] _img;
        private Vector2[] _pos, _vel;
        private float[] _life, _maxLife, _size, _endSize, _rot, _spin, _gravity, _drag;
        private Color[] _color;
        private bool[] _alive;
        private int _next;
        private int _aliveCount;

        public static Fx Create(Transform parent)
        {
            var layer = Ui.Rect("Fx", parent).Fill();
            // Own sub-canvas: hundreds of moving particles re-batch only this canvas, not the whole UI.
            layer.gameObject.AddComponent<Canvas>();
            var fx = layer.gameObject.AddComponent<Fx>();
            fx._layer = layer;
            fx.Allocate();
            return fx;
        }

        private void Allocate()
        {
            _rt = new RectTransform[Capacity];
            _img = new Image[Capacity];
            _pos = new Vector2[Capacity]; _vel = new Vector2[Capacity];
            _life = new float[Capacity]; _maxLife = new float[Capacity];
            _size = new float[Capacity]; _endSize = new float[Capacity];
            _rot = new float[Capacity]; _spin = new float[Capacity];
            _gravity = new float[Capacity]; _drag = new float[Capacity];
            _color = new Color[Capacity];
            _alive = new bool[Capacity];
            for (int i = 0; i < Capacity; i++)
            {
                var img = Instantiate(PrefabLibrary.Current.particle, _layer, false);
                img.enabled = false;
                _img[i] = img;
                _rt[i] = img.rectTransform;
            }
        }

        private Vector2 ToLocal(Vector3 world)
        {
            var p = _layer.InverseTransformPoint(world);
            return new Vector2(p.x, p.y);
        }

        /// <summary>Radial burst at a world position.</summary>
        public void Burst(Vector3 world, Color color, int count, Sprite sprite, float speed, float size,
            float life = 0.6f, float gravity = -1400f, float endSize = 0f, float drag = 1.5f)
        {
            var at = ToLocal(world);
            count = Perf.Particles(count);
            for (int k = 0; k < count; k++)
            {
                float a = Random.value * Mathf.PI * 2f;
                float sp = speed * Random.Range(0.45f, 1f);
                Spawn(at, new Vector2(Mathf.Cos(a) * sp, Mathf.Sin(a) * sp + speed * 0.35f), color, sprite,
                    size * Random.Range(0.7f, 1.2f), endSize * size, life * Random.Range(0.75f, 1.2f), gravity, drag, Random.Range(-360f, 360f));
            }
        }

        /// <summary>Confetti raining from the top edge.</summary>
        public void Confetti(int count, Color[] palette)
        {
            var r = _layer.rect;
            count = Perf.Particles(count);
            for (int k = 0; k < count; k++)
            {
                var pos = new Vector2(Random.Range(r.xMin, r.xMax), r.yMax + Random.Range(10f, 400f));
                var vel = new Vector2(Random.Range(-120f, 120f), Random.Range(-500f, -150f));
                float size = Random.Range(18f, 30f);
                Spawn(pos, vel, palette[k % palette.Length], Art.Square(), size, size,
                    Random.Range(2.2f, 3.4f), -380f, 0.3f, Random.Range(-540f, 540f), 0.6f);
            }
        }

        private void Spawn(Vector2 pos, Vector2 vel, Color c, Sprite sprite, float size, float endSize, float life,
            float gravity, float drag, float spin, float aspect = 1f)
        {
            int i = _next;
            _next = (_next + 1) % Capacity; // ring buffer: oldest particle is recycled when full
            if (!_alive[i]) _aliveCount++;
            _alive[i] = true;
            _pos[i] = pos; _vel[i] = vel;
            _life[i] = 0; _maxLife[i] = life;
            _size[i] = size; _endSize[i] = endSize;
            _rot[i] = Random.Range(0f, 360f); _spin[i] = spin;
            _gravity[i] = gravity; _drag[i] = drag;
            _color[i] = c;
            var img = _img[i];
            img.sprite = sprite;
            img.color = c;
            img.enabled = true;
            _rt[i].sizeDelta = new Vector2(size, size * aspect);
        }

        private void Update()
        {
            if (_aliveCount == 0) return;
            float dt = Time.deltaTime;
            for (int i = 0; i < Capacity; i++)
            {
                if (!_alive[i]) continue;
                _life[i] += dt;
                float t = _life[i] / _maxLife[i];
                if (t >= 1f)
                {
                    _alive[i] = false;
                    _img[i].enabled = false;
                    _aliveCount--;
                    continue;
                }
                var v = _vel[i];
                v.y += _gravity[i] * dt;
                v *= 1f / (1f + _drag[i] * dt);
                _vel[i] = v;
                _pos[i] += v * dt;
                _rot[i] += _spin[i] * dt;

                float s = Mathf.Lerp(1f, _endSize[i] / Mathf.Max(0.01f, _size[i]), t);
                var rt = _rt[i];
                rt.anchoredPosition = _pos[i];
                rt.localRotation = Quaternion.Euler(0, 0, _rot[i]);
                rt.localScale = new Vector3(s, s, 1);
                var c = _color[i];
                c.a *= t < 0.7f ? 1f : 1f - (t - 0.7f) / 0.3f;
                _img[i].color = c;
            }
        }
    }
}
