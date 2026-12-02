using System.Collections.Generic;
using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public class PathUpdateSystem : IEcsRunSystem
    {
        private readonly EcsFilter<PathUpdatedEvent> _pathUpdate;
        private readonly EcsFilter<UnitMovement, UnitPosition> _units;

        private EcsEntity _gameStateEntity;

        public PathUpdateSystem(EcsEntity gameStateEntity)
        {
            _gameStateEntity = gameStateEntity;
        }

        public void Run()
        {
            foreach (var i in _pathUpdate)
            {
                var pathUpdate = _pathUpdate.Get1(i);
                var updatedPath = GridPathfinder.FindPath(
                    pathUpdate.start,
                    pathUpdate.destination,
                    pathUpdate.width,
                    pathUpdate.height,
                    pathUpdate.blockedCells
                    ).ToArray();

                GeneratePathGhosts(updatedPath);

                foreach (var k in _units)
                {
                    ref var movement = ref _units.Get1(k);
                    ref var position = ref _units.Get2(k);
                    var pos = new Vector2Int((int)position.value.x, (int)position.value.z);

                    var updatedUnitPath = GridPathfinder.FindPath(
                        pos,
                        pathUpdate.destination,
                        pathUpdate.width,
                        pathUpdate.height,
                        pathUpdate.blockedCells
                        ).ToArray();

                    if (updatedUnitPath != null && updatedUnitPath.Length > 0)
                    {
                        movement.path = updatedUnitPath;
                        movement.pathIndex = 0;
                    }
                }

                _pathUpdate.GetEntity(i).Destroy();
            }
        }

        private void GeneratePathGhosts(Vector2Int[] path)
        {
            ref var levelGhosts = ref _gameStateEntity.Get<LevelPathGhostComponent>();

            foreach (var lg in levelGhosts.ghosts)
            {
                Object.Destroy(lg);
            }

            levelGhosts.ghosts.Clear();

            for (int i = 1; i < path.Length - 1; i++)
            {
                var spawnPon = new Vector3(path[i].x, 0f, path[i].y);
                var direction = GetDirection(path[i], path[i + 1]);

                var spawnedGhost = Object.Instantiate(levelGhosts.ghostPrefab,
                    spawnPon, direction, levelGhosts.ghostsParent);                

                levelGhosts.ghosts.Add(spawnedGhost);
            }
        }

        private Quaternion GetDirection(Vector2Int current, Vector2Int next)
        {
            Vector3 direction = new Vector3(
                next.x - current.x,
                0,
                next.y - current.y
            );
            return Quaternion.LookRotation(direction);
        }
    }
}