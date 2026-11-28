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

                if (debuff.remainingTime <= 0f)
                {
                    debuff.target.Get<DebuffChangedEvent>();

                    if (debuff.target.Has<UnitViewComponent>())
                    {
                        var view = debuff.target.Get<UnitViewComponent>();

                        if (view.view != null)
                        {
                            view.view.ToggleSlowEffect(false);
                        }
                    }

                    _filter.GetEntity(i).Destroy();
                }
            }
        }
    }
}