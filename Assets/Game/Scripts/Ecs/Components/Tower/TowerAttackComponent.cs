using UnityEngine;

namespace TD
{
    public struct TowerAttackComponent
    {
        public Transform muzzleTrans;
        public float attackCooldownDuration;
        public float attackCooldownTimer;
        public float attackAoeRadius;
        public ProjectileView projectilePrefab;
        public ParticleSystem projectileDeathEffectPrefab;
        public string[] shootSounds;
        public DebuffData[] debuffs;
    }
}