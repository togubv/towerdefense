using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public class BuildingUpgradeSystem : IEcsRunSystem
    {
        private readonly EcsFilter<BuildingUpgradeRequest> _filter;

        private readonly EcsWorld _world;
        private readonly EcsEntity _gameStateEntity;


        public BuildingUpgradeSystem(EcsEntity gameStateEntity)
        {
            _gameStateEntity = gameStateEntity;
        }

        public void Run()
        {
            foreach (var i in _filter)
            {                
                ref var upgradeRequest = ref _filter.Get1(i);
                var buildingEntity = upgradeRequest.buildingEntity;

                var cost = upgradeRequest.upgradeData.costs;
                ref var currency = ref _gameStateEntity.Get<PlayerCurrencyComponent>();

                bool canPurchase = CurrencyUtility.CanPurchase(currency, cost);

                if (canPurchase)
                {
                    var changeCurrencyEntity = _world.NewEntity();
                    ref var changeCurrency = ref changeCurrencyEntity.Get<DecreaseCurrencyCommand>();
                    changeCurrency.amount = cost;

                    buildingEntity.Get<BuildingComponent>() = new BuildingComponent
                    {
                        buildingId = upgradeRequest.upgradeData.data.id
                    };

                    ref var attack = ref buildingEntity.Get<TowerAttackComponent>();
                    attack.attackCooldownDuration = upgradeRequest.upgradeData.data.attackPerSeconds;
                    attack.projectilePrefab = upgradeRequest.upgradeData.data.projectilePrefab;
                    attack.debuffs = upgradeRequest.upgradeData.data.projectileDebuffs;
                    attack.attackAoeRadius = upgradeRequest.upgradeData.data.attackAoeRadius;
                    attack.projectileDeathEffectPrefab = upgradeRequest.upgradeData.data.projectileDeathEffectPrefab;
                    attack.shootSounds = upgradeRequest.upgradeData.data.shootSounds;

                    Object.Destroy(buildingEntity.Get<BuildingViewComponent>().view.gameObject);
                    buildingEntity.Del<BuildingViewComponent>();

                    var spawnPos = buildingEntity.Get<UnitPosition>().value;

                    buildingEntity.Get<BuildingViewWaiter>() = new BuildingViewWaiter()
                    {
                        poolData = upgradeRequest.upgradeData.data,
                        spawnPos = spawnPos
                    };

                    var hideUpgradeContainerEntity = _world.NewEntity();
                    ref var nullEvent = ref hideUpgradeContainerEntity.Get<ObjectClickedEvent>();
                    nullEvent.view = null;
                }

                _filter.GetEntity(i).Destroy();
            }
        }
    }
}