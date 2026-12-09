using System.Collections.Generic;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>Bee pool with a free-list (O(1) acquire / release) and an in-flight counter.</summary>
    public sealed class Swarm
    {
        private readonly Transform _layer;
        private readonly IBeeListener _owner;
        private readonly Bee _prefab;
        private readonly Stack<Bee> _free = new Stack<Bee>();

        public Swarm(Transform layer, IBeeListener owner, Bee prefab, float beeSpeed, int prewarm = 30)
        {
            _layer = layer;
            _owner = owner;
            _prefab = prefab;
            BeeSpeed = beeSpeed;
            WorldScale = layer.lossyScale.x;
            for (int i = 0; i < prewarm; i++) _free.Push(Bee.Create(_prefab, _layer));
        }

        public int InFlight { get; private set; }

        /// <summary>Canvas units per second.</summary>
        public float BeeSpeed { get; }

        /// <summary>Speed booster factor; 0 freezes every bee while a menu is open.</summary>
        public float SpeedMultiplier { get; set; } = 1f;

        /// <summary>Canvas units to world units for the bee layer.</summary>
        public float WorldScale { get; private set; }

        /// <summary>Call after the stage was refitted to a new screen size.</summary>
        public void RefreshScale() => WorldScale = _layer.lossyScale.x;

        public void Send(Vector3 slot, Vector3 laneBottom, Vector3 laneTop, Vector3 pixel, Vector3 hive, Color cargo, int cell)
        {
            var bee = _free.Count > 0 ? _free.Pop() : Bee.Create(_prefab, _layer);
            bee.transform.SetAsLastSibling();
            InFlight++;
            bee.Launch(slot, laneBottom, laneTop, pixel, hive, cargo, cell, this);
        }

        internal void Grabbed(int cell, Vector3 world) => _owner.OnBeeGrab(cell, world);

        internal void Delivered(Bee bee)
        {
            InFlight--;
            _free.Push(bee);
            _owner.OnBeeDeliver();
        }
    }
}
