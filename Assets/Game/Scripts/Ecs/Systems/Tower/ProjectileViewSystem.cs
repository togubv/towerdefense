using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public class ProjectileViewSystem : IEcsRunSystem
    {
        private readonly Transform _parent;

        private readonly EcsFilter<ProjectileViewWaiter> _filter;

        public ProjectileViewSystem(Transform parent)
        {
            _parent = parent;
        }

        public void Run()
        {
            foreach (var i in _filter)
            {
                ref var viewWaiter = ref _filter.Get1(i);
                var entity = _filter.GetEntity(i);

                ProjectileView view = Object.Instantiate(viewWaiter.viewPrefab, viewWaiter.spawnPos,
                    Quaternion.identity, _parent);

                ref var viewComponent = ref entity.Get<ProjectileViewComponent>();
                viewComponent.trans = view.transform;
                viewComponent.view = view;

                entity.Del<ProjectileViewWaiter>();
            }
        }
    }
}