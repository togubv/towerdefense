using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public class SpatialGridUpdateSystem : IEcsRunSystem
    {
        private readonly EcsFilter<UnitPosition, SpatialGridComponent> _filter;

        private readonly SpatialGrid _spatialGrid;

        public SpatialGridUpdateSystem(SpatialGrid spatialGrid)
        {
            _spatialGrid = spatialGrid;
        }

        public void Run()
        {
            foreach (var i in _filter)
            {
                ref var position = ref _filter.Get1(i);
                ref var grid = ref _filter.Get2(i);
                var unitEntity = _filter.GetEntity(i);

                Vector2Int newCell = _spatialGrid.GetCell(position.value);

                if (unitEntity.Has<IsDeadTag>())
                {
                    _spatialGrid.Remove(grid.currentCell, unitEntity);
                    unitEntity.Del<SpatialGridComponent>();
                    continue;
                }

                if (newCell == grid.currentCell)
                {
                    continue;
                }

                var entity = _filter.GetEntity(i);

                _spatialGrid.Remove(grid.currentCell, entity);
                _spatialGrid.Add(newCell, entity);

                grid.currentCell = newCell;
            }
        }
    }
}