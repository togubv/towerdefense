using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public class EffectSpawnSystem : IEcsRunSystem
    {
        private readonly EcsFilter<SpawnEffectRequest> _filter;

        public void Run()
        {
            foreach (var i in _filter)
            {
                ref var request = ref _filter.Get1(i);

                ParticleSystem spawnedEffect;

                if (request.target == null)
                {
                    spawnedEffect = Object.Instantiate(request.effectPrefab, request.worldPos,
                        Quaternion.identity);
                }
                else
                {
                    spawnedEffect = Object.Instantiate(request.effectPrefab, request.target);
                }

                Object.Destroy(spawnedEffect.gameObject, spawnedEffect.main.duration);

                _filter.GetEntity(i).Destroy();
            }
        }
    }
}