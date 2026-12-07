using Leopotam.Ecs;

namespace TD
{
    public class InputProcessingUISystem : IEcsRunSystem
    {
        private readonly EcsFilter<ClickUIRequest> _filter;

        private readonly EcsWorld _world;

        public void Run()
        {
            foreach (var i in _filter)
            {
                ref var clickRequest = ref _filter.Get1(i);
                var requestEntity = _world.NewEntity();

                switch (clickRequest.requestType)
                {
                    case UIRequestType.BuildingSelect:
                        ref var buildRequest = ref requestEntity.Get<BuildRequest>();
                        buildRequest.buildingId = clickRequest.id;
                        break;

                    case UIRequestType.TownUpgrade:
                        ref var townUpgradeRequest = ref requestEntity.Get<TownUpgradeRequest>();
                        if (System.Enum.TryParse(clickRequest.id, out TownUpgradeType upgradeType))
                        {
                            townUpgradeRequest.upgradeType = upgradeType;
                        }
                        break;

                    case UIRequestType.NextWave:
                        requestEntity.Get<StartNextWaveRequest>();
                        break;
                }

                _filter.GetEntity(i).Destroy();
            }
        }
    }
}