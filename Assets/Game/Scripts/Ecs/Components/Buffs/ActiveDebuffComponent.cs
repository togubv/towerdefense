using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public struct ActiveDebuffComponent
    {
        public EcsEntity target;
        public DebuffType type;
        public ParticleSystem targetEffect;
        public float remainingTime;
        public float value;
        public float periodTime;
        public float remainingPeriodTimer;
    }
}