using Leopotam.Ecs;

namespace TD
{
    public class WavesUpdateSystem : IEcsRunSystem
    {
        private readonly EcsFilter<MobDeathEvent> _mobDeath;
        private readonly EcsFilter<WaveComponent> _wave;
        private readonly EcsFilter<StartNextWaveRequest> _nextWave;

        private EcsWorld _world;
        private GameUIView _gameView;
        private StaticDataProvider _staticData;

        public WavesUpdateSystem(EcsWorld world,
            GameUIView gameView,
            StaticDataProvider staticData)
        {
            _world = world;
            _gameView = gameView;
            _staticData = staticData;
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
    }
}