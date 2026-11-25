using UnityEngine;

namespace TD
{
    public struct TowerAttackComponent
    {
        public Transform muzzleTrans;
        public float attackCooldownDuration;
        public float attackCooldownTimer;
        public DebuffData[] debuffs;
    }
}