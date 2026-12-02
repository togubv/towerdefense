using System.Collections.Generic;
using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public class ProjectileMovementSystem : IEcsRunSystem
    {
        private readonly EcsFilter<ProjectileComponent, ProjectilePosition> _filter;

        private readonly EcsWorld _world;
        private readonly SpatialGrid _spatialGrid;

        private readonly List<EcsEntity> _results = new();

        public ProjectileMovementSystem(SpatialGrid spatialGrid)
        {
            _spatialGrid = spatialGrid;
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
                        if (projectile.damageAoeRadius > 0f)
                        {
                            _spatialGrid.GetEntitiesInRadius(
                                projectile.lastPoint,
                                projectile.damageAoeRadius,
                                _results);

                            float radiusSqr = projectile.damageAoeRadius * 
                                projectile.damageAoeRadius;

                            for (int j = 0; j < _results.Count; j++)
                            {
                                EcsEntity target = _results[j];

                                if (target.IsAlive() == false)
                                {
                                    continue;
                                }

                                ref var targetPos = ref target.Get<UnitPosition>();

                                if ((targetPos.value - position.value).sqrMagnitude > radiusSqr)
                                {
                                    continue;
                                }

                                DamageTarget(target, projectile.damageValue);
                                AddDebuffsToTarget(target, projectile.debuffs);
                            }
                        }
                        else
                        {
                            DamageTarget(projectile.target, projectile.damageValue);
                            AddDebuffsToTarget(projectile.target, projectile.debuffs);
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

                    if (projectile.effectPrefab != null)
                    {
                        _world.NewEntity().Get<SpawnEffectRequest>() = new SpawnEffectRequest
                        {
                            effectPrefab = projectile.effectPrefab,
                            worldPos = projectile.lastPoint
                        };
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

        private void DamageTarget(EcsEntity target, float damageValue)
        {
            target.Get<DamageEvent>() = new DamageEvent
            {
                value = damageValue
            };
        }

        private void AddDebuffsToTarget(EcsEntity projectileTarget, DebuffData[] debuffs)
        {
            foreach (var d in debuffs)
            {
                _world.NewEntity().Replace(new AddDebuffRequest
                {
                    target = projectileTarget,
                    debuffType = d.debuffType,
                    duration = d.duration,
                    periodTime = d.periodTime,
                    targetEffectPrefab = d.targetEffectPrefab,
                    value = d.value,
                });
            }
        }
    }
}