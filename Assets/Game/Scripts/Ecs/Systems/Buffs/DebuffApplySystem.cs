using Leopotam.Ecs;

namespace TD
{
    public class DebuffApplySystem : IEcsRunSystem
    {
        private readonly EcsFilter<AddDebuffRequest> _filter;
        private readonly EcsFilter<ActiveDebuffComponent> _debuffs;

        private readonly EcsWorld _world;

        public DebuffApplySystem(EcsWorld world)
        {
            _world = world;
        }

        public void Run()
        {
            foreach (var i in _filter)
            {
                ref var request = ref _filter.Get1(i);

                if (request.target.IsAlive() == false)
                {
                    continue;
                }

                ApplyDebuff(request);                

                _filter.GetEntity(i).Destroy();
            }
        }

        private void ApplyDebuff(AddDebuffRequest request)
        {
            foreach (var i in _debuffs)
            {
                ref var debuff = ref _debuffs.Get1(i);

                if (debuff.target.Equals(request.target) &&
                    debuff.type == request.debuffType)
                {
                    debuff.remainingTime = request.duration;
                    debuff.value = request.value;
                    return;
                }
            }

            if (request.target.Has<UnitViewComponent>())
            {
                var view = request.target.Get<UnitViewComponent>();

                if (view.view != null)
                {
                    view.view.ToggleSlowEffect(true);
                }
            }

            request.target.Get<DebuffChangedEvent>();

            _world.NewEntity().Replace(new ActiveDebuffComponent
            {
                target = request.target,
                type = request.debuffType,
                remainingTime = request.duration,
                value = request.value
            });
        }
    }
}