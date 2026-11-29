using Leopotam.Ecs;

namespace TD
{
    public class CurrencyUpdateSystem : IEcsRunSystem
    {
        private readonly EcsFilter<CurrencyChangedEvent> _filter;

        private readonly GameUIView _view;
        private readonly BuildUIView _buildView;
        private readonly UpgradeUIView _upgradeView;
        private readonly EcsEntity _gameStateEntity;

        public CurrencyUpdateSystem(EcsEntity gameStateEntity,
            GameUIView view,
            BuildUIView buildView,
            UpgradeUIView upgradeView)
        {
            _gameStateEntity = gameStateEntity;
            _view = view;
            _buildView = buildView;
            _upgradeView = upgradeView;
        }

        public void Run()
        {
            foreach (var i in _filter)
            {
                ref var changed = ref _filter.Get1(i);
                var playerCurrency = _gameStateEntity.Get<PlayerCurrencyComponent>();

                _view.SetCurrencyValue(changed.currency, changed.value);
                _buildView.UpdateBuildingsAvailables(playerCurrency.amount);
                _upgradeView.UpdateBuildingsAvailables(playerCurrency.amount);

                _filter.GetEntity(i).Destroy();
            }
        }
    }
}