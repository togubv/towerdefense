using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public class WaveSpawnSystem : IEcsRunSystem
    {
        private readonly EcsFilter<WaveSpawnComponent> _filter;

        private readonly EcsWorld _world;
        private readonly GridManager _gridManager;

        public WaveSpawnSystem(EcsWorld world,
            GridManager gridManager)
        {
            _world = world;
            _gridManager = gridManager;
        }

        public void Run()
        {
            foreach (var i in _filter)
            {
                ref var wave = ref _filter.Get1(i);

                wave.spawnPeriodTimer += Time.deltaTime;

                if (wave.spawnPeriodTimer >= wave.spawnPeriod)
                {
                    wave.spawnPeriodTimer = 0f;

                    var requestEntity = _world.NewEntity();
                    ref var spawnRequest = ref requestEntity.Get<SpawnUnitRequest>();
                    spawnRequest.data = wave.mobData;
                    spawnRequest.worlsPos = 
                        new Vector3(_gridManager.startCell.x, 0f, _gridManager.startCell.y);

                    wave.spawnedValue += 1;

                    if (wave.spawnedValue >= wave.amount)
                    {
                        _filter.GetEntity(i).Destroy();
                    }
                }
            }
        }
    }
}