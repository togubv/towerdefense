using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public struct ProjectileComponent
    {
        public EcsEntity target;
        public Vector3 lastPoint;
        public float speed;
        public int damageValue;
        public DebuffData[] debuffs;
    }
}