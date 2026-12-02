using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public struct AddDebuffRequest
    {
        public EcsEntity target;
        public DebuffType debuffType;
        public ParticleSystem targetEffectPrefab;
        public float duration;
        public float value;
        public float periodTime;
    }
}