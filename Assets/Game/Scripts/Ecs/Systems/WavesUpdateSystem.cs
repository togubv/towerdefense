using Leopotam.Ecs;

namespace TD
{
    public class WavesUpdateSystem : IEcsRunSystem
    {
        private readonly EcsFilter<MobDeathEvent> _mobDeath;
        private readonly EcsFilter<WaveComponent> _wave;
        private readonly EcsFilter<StartNextWaveRequest> _nextWave;

        private readonly EcsWorld _world;
        private readonly GameUIView _gameView;
        private readonly StaticDataProvider _staticData;
        private readonly EcsEntity _gameStateEntity;

        public WavesUpdateSystem(GameUIView gameView,
            StaticDataProvider staticData,
            EcsEntity gameStateEntity)
        {
            _gameView = gameView;
            _staticData = staticData;
            _gameStateEntity = gameStateEntity;
        }

        public void Run()
        {
            foreach (var i in _mobDeath)
            {
                var mobDeath = _mobDeath.Get1(i);

                foreach (var k in _wave)
                {
                    ref var wave = ref _wave.Get1(k);

                    if (wave.mobId == mobDeath.modId)
                    {
                        wave.completedMobsAmount += 1;

                        if (wave.completedMobsAmount == wave.mobsAmount)
                        {
                            RewardWaveGoldIncome();
                            _gameView.ShowNextWaveContainer();
                        }
                    }
                }

                _mobDeath.GetEntity(i).Destroy();
            }

            foreach (var i in _nextWave)
            {
                foreach (var k in _wave)
                {
                    ref var waveComponent = ref _wave.Get1(k);
                    waveComponent.waveIndex += 1;

                    var waveData = _staticData.GetWaveData(waveComponent.wavesId);

                    if (waveComponent.waveIndex < waveData.mobs.Length)
                    {

                        var waveMobs = waveData.mobs[waveComponent.waveIndex];
                        var mobData = _staticData.GetMobData(waveMobs.mobId);

                        var waveEntity = _world.NewEntity();
                        ref var wave = ref waveEntity.Get<WaveSpawnComponent>();
                        wave.mobData = mobData;
                        wave.spawnPeriod = waveMobs.spawnPeriod;
                        wave.amount = waveMobs.amount;
                        wave.spawnedValue = 0;
                        wave.spawnPeriodTimer = 0f;

                        waveComponent.mobId = waveMobs.mobId;
                        waveComponent.mobsAmount = waveMobs.amount;
                        waveComponent.completedMobsAmount = 0;
                    }
                }

                _nextWave.GetEntity(i).Destroy();
            }
        }

        private void RewardWaveGoldIncome()
        {
            int goldIncomeValue = 0;

            foreach (var u in _gameStateEntity.Get<TownUpgradesComponent>().upgrades)
            {
                if (u.upgradeType == TownUpgradeType.GoldIncome)
                {
                    goldIncomeValue = u.level;
                }
            }

            var inreaseCurrencyEntity = _world.NewEntity();
            ref var inreaseCurrency = ref inreaseCurrencyEntity.Get<IncreaseCurrencyCommand>();
            inreaseCurrency.amount = new CurrencyAmount[]
            {
                new()
                {
                    currency = CurrencyType.Gold,
                    value = goldIncomeValue
                }
            };

            UnityEngine.Debug.Log($"Gold income reward: {goldIncomeValue}");
        }
    }
}