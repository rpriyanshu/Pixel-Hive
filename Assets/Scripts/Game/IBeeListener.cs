using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>Receives bee lifecycle callbacks. An interface instead of per-bee lambdas = zero allocations per trip.</summary>
    public interface IBeeListener
    {
        void OnBeeGrab(int cell, Vector3 world);
        void OnBeeDeliver();
    }
}
