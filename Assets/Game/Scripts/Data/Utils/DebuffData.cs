using System;
using UnityEngine;

namespace TD
{
    [Serializable]
    public class DebuffData
    {
        public DebuffType debuffType;
        public ParticleSystem targetEffectPrefab;
        public float duration;
        public float value;
        public float periodTime;
    }
}