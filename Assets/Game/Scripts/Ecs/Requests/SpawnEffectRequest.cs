using UnityEngine;

namespace TD
{
    public struct SpawnEffectRequest
    {
        public ParticleSystem effectPrefab;
        public Vector3 worldPos;
        public Transform target;
    }
}