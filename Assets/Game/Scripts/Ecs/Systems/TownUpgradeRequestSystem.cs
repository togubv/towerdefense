using System.Collections.Generic;
using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public class TownUpgradeRequestSystem : IEcsRunSystem
    {
        private readonly EcsFilter<TownUpgradeRequest> _filter;

        private readonly EcsWorld _world;
        private readonly EcsEntity _gameStateEntity;
        private readonly StaticDataProvider _staticData;
        private readonly BuildUIView _buildView;
        private readonly GameUIView _gameView;

        public TownUpgradeRequestSystem(EcsEntity gameStateEntity,
            StaticDataProvider staticData,
            BuildUIView buildView,
            GameUIView gameView)
        {
            _gameStateEntity = gameStateEntity;
            _staticData = staticData;
            _buildView = buildView;
            _gameView = gameView;
        }

        public void Run()
        {
            foreach (var i in _filter)
            {
                ref var upgradeRequest = ref _filter.Get1(i);
                var playerCurrency = _gameStateEntity.Get<PlayerCurrencyComponent>();
                var upgradeData = _staticData.GetTownUpgradeData(upgradeRequest.upgradeType);
                ref var upgradesComponent = ref _gameStateEntity.Get<TownUpgradesComponent>();
                var upgradeState = GetTownUpgradeData(upgradesComponent.upgrades, upgradeRequest.upgradeType);

                int exponent = Mathf.Max(0, upgradeState.level - 1);
                int finalValue = Mathf.RoundToInt(upgradeData.baseGoldCost *
                    Mathf.Pow(upgradeData.goldCostMultiplier, exponent));

                var costs = new CurrencyAmount[]
                {
                    new()
                    {
                        currency = CurrencyType.Gold,
                        value = finalValue
                    }
                };

                if (CurrencyUtility.CanPurchase(playerCurrency, costs))
                {
                    var changeCurrencyEntity = _world.NewEntity();
                    ref var changeCurrency = ref changeCurrencyEntity.Get<DecreaseCurrencyCommand>();
                    changeCurrency.amount = costs;

                    upgradeState.level += 1;
                    Debug.Log($"{upgradeState.upgradeType} upgraded to level {upgradeState.level}");

                    exponent = Mathf.Max(0, upgradeState.level - 1);
                    finalValue = Mathf.RoundToInt(upgradeData.baseGoldCost *
                        Mathf.Pow(upgradeData.goldCostMultiplier, exponent));

                    costs[0].value = finalValue;

                    _buildView.SetTownUpgradeCosts(upgradeData.upgradeType.ToString(), costs);
                    _gameView.SetGoldIncomeValue(upgradeState.level);
                }
                else
                {
                    Debug.Log("NOT ENOUGH CURRENCY!");
                }

                _filter.GetEntity(i).Destroy();
            }
        }

        public TownUpgradeData GetTownUpgradeData(List<TownUpgradeData> list, TownUpgradeType upgradeType)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].upgradeType == upgradeType)
                {
                    return list[i];
                }
            }

            list.Add(new TownUpgradeData() { upgradeType = upgradeType, level = 0 });
            return list[^1];
        }
    }
}