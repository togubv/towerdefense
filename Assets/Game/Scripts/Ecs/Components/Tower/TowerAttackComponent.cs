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
        public string[] shootSounds;
        public DebuffData[] debuffs;
    }
}