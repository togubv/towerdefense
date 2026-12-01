using System.Collections.Generic;
using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public class SpatialGrid
    {
        private readonly float _cellSize;

        private Dictionary<Vector2Int, List<EcsEntity>> _cells = new();

        public SpatialGrid(float cellSize)
        {
            _cellSize = cellSize;
        }

        public void GetEntitiesInRadius(
            Vector3 position,
            float radius,
            List<EcsEntity> results)
        {
            results.Clear();

            Vector2Int minCell = GetCell(position - new Vector3(radius, 0, radius));
            Vector2Int maxCell = GetCell(position + new Vector3(radius, 0, radius));

            for (int x = minCell.x; x <= maxCell.x; x++)
            {
                for (int z = minCell.y; z <= maxCell.y; z++)
                {
                    if (_cells.TryGetValue(new Vector2Int(x, z), out var entities) == false)
                    {
                        continue;
                    }

                    for (int i = 0; i < entities.Count; i++)
                    {
                        EcsEntity entity = entities[i];

                        if (entity.IsAlive() == false)
                        {
                            continue;
                        }

                        results.Add(entity);
                    }
                }
            }
        }

        public Vector2Int GetCell(Vector3 position)
        {
            return new Vector2Int(
                Mathf.FloorToInt(position.x / _cellSize),
                Mathf.FloorToInt(position.z / _cellSize)
                );
        }

        public void Add(Vector2Int cell, EcsEntity entity)
        {
            if (_cells.TryGetValue(cell, out var entities) == false)
            {
                entities = new List<EcsEntity>();
                _cells.Add(cell, entities);
            }

            entities.Add(entity);
        }

        public void Remove(Vector2Int cell, EcsEntity entity)
        {
            if (_cells.TryGetValue(cell, out var entities) == false)
            {
                return;
            }

            entities.Remove(entity);

            if (entities.Count == 0)
            {
                _cells.Remove(cell);
            }
        }

        public List<EcsEntity> GetCellEntities(Vector2Int cell)
        {
            if (_cells.TryGetValue(cell, out var entities))
            {
                return entities;
            }

            return null;
        }
    }
}