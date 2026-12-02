using Leopotam.Ecs;

namespace TD
{
    public class TowerAttackSystem : IEcsRunSystem
    {
        private readonly EcsFilter<TowerAttackComponent, TowerTargetComponent, UnitPosition> _filter;

        private readonly EcsWorld _world;

        public void Run()
        {
            foreach (var i in _filter)
            {
                ref var entity = ref _filter.GetEntity(i);
                ref var attack = ref _filter.Get1(i);
                ref var targetComp = ref _filter.Get2(i);

                if (attack.attackCooldownTimer > 0f)
                {
                    continue;
                }

                if (targetComp.target == EcsEntity.Null ||
                    targetComp.target.IsAlive() == false ||
                    targetComp.target.Has<IsDeadTag>())
                {
                    entity.Del<TowerTargetComponent>();
                    continue;
                }

                attack.attackCooldownTimer = attack.attackCooldownDuration;

                var projectileEntity = _world.NewEntity();

                projectileEntity.Get<ProjectileComponent>() = new ProjectileComponent
                {
                    target = targetComp.target,
                    speed = 10f,
                    damageValue = 1,
                    damageAoeRadius = attack.attackAoeRadius,
                    effectPrefab = attack.projectileDeathEffectPrefab,
                    debuffs = attack.debuffs
                };

                projectileEntity.Get<ProjectilePosition>() = new ProjectilePosition
                {
                    value = attack.muzzleTrans.position
                };

                projectileEntity.Get<ProjectileViewWaiter>() = new ProjectileViewWaiter
                {
                    viewPrefab = attack.projectilePrefab,
                    spawnPos = attack.muzzleTrans.position,
                };

                var shootSoundEntity = _world.NewEntity();
                ref var shootSound = ref shootSoundEntity.Get<AudioEventComponent>();
                shootSound.ids = attack.shootSounds;
                shootSound.position = attack.muzzleTrans.position;
            }
        }
    }
}