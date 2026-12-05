using System;
using Leopotam.Ecs;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TD
{
    public class PathUpdateSystem : IEcsRunSystem
    {
        private enum RoadType
        {
            Straight,
            Corner
        }

        private struct RoadVisualData
        {
            public RoadType type;
            public float rotation;
            public bool mirror;

            public RoadVisualData(RoadType type, float rotation, bool mirror = false)
            {
                this.type = type;
                this.rotation = rotation;
                this.mirror = mirror;
            }
        }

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
                var spawnPos = new Vector3(path[i].x, 0.5f, path[i].y);

                Vector2Int previous = path[i - 1];
                Vector2Int current = path[i];
                Vector2Int next = path[i + 1];
                Vector2Int inDirection = GetDirection(previous, current);
                Vector2Int outDirection = GetDirection(current, next);
                bool isStraight = inDirection == outDirection;

                GameObject prefab;
                Quaternion rotation;
                bool mirror = false;

                if (isStraight)
                {
                    prefab = levelGhosts.ghostPrefab;

                    float angle = GetStraightRotation(outDirection);
                    rotation = Quaternion.Euler(0f, angle, 0f);
                }
                else
                {
                    prefab = levelGhosts.ghostCornerPrefab;
                    RoadVisualData visual = GetCornerVisual(inDirection, outDirection);
                    rotation = Quaternion.Euler(0f, visual.rotation, 0f);
                    mirror = visual.mirror;
                }

                GameObject spawnedGhost = Object.Instantiate(prefab,
                    spawnPos, rotation, levelGhosts.ghostsParent
                    );

                if (mirror)
                {
                    Vector3 scale = spawnedGhost.transform.localScale;
                    scale.x *= -1f;
                    spawnedGhost.transform.localScale = scale;
                }

                levelGhosts.ghosts.Add(spawnedGhost);
            }
        }

        private float GetStraightRotation(Vector2Int direction)
        {
            if (direction == Vector2Int.up)
            {
                return 0f;
            }

            if (direction == Vector2Int.right)
            {
                return 90f;
            }

            if (direction == Vector2Int.down)
            {
                return 180f;
            }

            if (direction == Vector2Int.left)
            {
                return 270f;
            }

            return 0f;
        }

        private RoadVisualData GetCornerVisual(
            Vector2Int inDirection,
            Vector2Int outDirection)
        {
            int cross = inDirection.x * outDirection.y -
                        inDirection.y * outDirection.x;

            bool mirror = cross < 0;
            float angle = -Vector2.SignedAngle(
                Vector2.up,
                new Vector2(inDirection.x, inDirection.y)
            );

            return new RoadVisualData(
                RoadType.Corner,
                angle,
                mirror
            );
        }

        private Vector2Int GetDirection(Vector2Int from, Vector2Int to)
        {
            Vector2Int direction = to - from;

            return new Vector2Int(
                Math.Sign(direction.x),
                Math.Sign(direction.y)
            );
        }
    }
}