using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public class DebuffDurationSystem : IEcsRunSystem
    {
        private readonly EcsFilter<ActiveDebuffComponent> _filter;

        public void Run()
        {
            foreach (var i in _filter)
            {
                ref var debuff = ref _filter.Get1(i);

                if (debuff.target.IsAlive() == false)
                {
                    _filter.GetEntity(i).Destroy();
                    continue;
                }

                debuff.remainingTime -= Time.deltaTime;

                if (debuff.periodTime > 0f)
                {
                    debuff.remainingPeriodTimer -= Time.deltaTime;

                    if (debuff.remainingPeriodTimer <= 0f)
                    {
                        debuff.target.Get<DamageEvent>() = new DamageEvent
                        {
                            value = debuff.value
                        };

                        debuff.remainingPeriodTimer = debuff.periodTime;
                    }
                }

                if (debuff.remainingTime <= 0f)
                {
                    debuff.target.Get<DebuffChangedEvent>();

                    if (debuff.target.Has<UnitViewComponent>())
                    {
                        var view = debuff.target.Get<UnitViewComponent>();

                        if (view.view != null)
                        {
                            switch (debuff.type)
                            {
                                case DebuffType.Slow:
                                    view.view.ToggleSlowEffect(false);
                                    break;

                                case DebuffType.Burn:
                                    if (debuff.targetEffect != null)
                                    {
                                        Object.Destroy(debuff.targetEffect.gameObject);
                                    }
                                    break;
                            }
                        }
                    }

                    _filter.GetEntity(i).Destroy();
                }
            }
        }
    }
}