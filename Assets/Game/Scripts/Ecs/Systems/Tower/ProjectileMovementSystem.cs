using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public class ProjectileMovementSystem : IEcsRunSystem
    {
        private readonly EcsFilter<ProjectileComponent, ProjectilePosition> _filter;

        private EcsWorld _world;

        public ProjectileMovementSystem(EcsWorld world)
        {
            _world = world;
        }

        public void Run()
        {
            foreach (var i in _filter)
            {
                ref var projectile = ref _filter.Get1(i);
                ref var position = ref _filter.Get2(i);

                var targetPosition = projectile.lastPoint;
                bool targetIsAlive = projectile.target.IsAlive();

                if (targetIsAlive)
                {
                    targetPosition = projectile.target.Get<UnitPosition>().value;
                    projectile.lastPoint = targetPosition;
                }

                var distance = (targetPosition - position.value).sqrMagnitude;

                if (distance < 0.1f * 0.1f)
                {
                    if (targetIsAlive)
                    {
                        projectile.target.Get<DamageEvent>() = new DamageEvent
                        {
                            value = projectile.damageValue
                        };

                        foreach (var d in projectile.debuffs)
                        {
                            _world.NewEntity().Replace(new AddDebuffRequest
                            {
                                target = projectile.target,
                                debuffType = d.debuffType,
                                duration = d.duration,
                                value = d.value
                            });
                        }
                    }

                    var entity = _filter.GetEntity(i);

                    if (entity.Has<ProjectileViewComponent>())
                    {
                        var view = entity.Get<ProjectileViewComponent>();

                        if (view.view != null)
                        {
                            Object.Destroy(view.view.gameObject);
                        }
                    }

                    _filter.GetEntity(i).Destroy();
                    continue;
                }
                
                position.value = Vector3.MoveTowards(
                    position.value,
                    targetPosition,
                    projectile.speed * Time.deltaTime
                );
            }
        }
    }
}