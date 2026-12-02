using System;
using UnityEngine;
using NaughtyAttributes;
using System.Collections.Generic;


#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace TD
{
    public class LevelGenerator : MonoBehaviour
    {
        [Serializable]
        private class ObstacleData
        {
            public char id;
            public GameObject prefab;
        }

        public List<Vector2Int> blockedCells => _blockedCells;

        [SerializeField] private VoxelsGenerator _voxelsGenerator;
        [TextArea(10, 10)]
        [SerializeField] private string _matrixText;
        [SerializeField] private Transform _obstaclesParent;
        [SerializeField] private ObstacleData[] _obstacles;
        
        [SerializeField] private List<Vector2Int> _blockedCells = new List<Vector2Int>();
        [SerializeField] private List<GameObject> _spawnedObstacles = new List<GameObject>();

        [Button("Generate")]
        public void GeneratePlane()
        {
            if (_matrixText == string.Empty)
            {
                return;
            }

            Clear();

            string[] rows = _matrixText.Split(
                new[] { "\r\n", "\n", "\r" },
                StringSplitOptions.RemoveEmptyEntries
            );

            int height = rows.Length;
            int width = rows[0].Length;

            if (width != _voxelsGenerator.matrixSize.x)
            {
                Debug.LogError($"Matrix size does not match Grid size! ({height}, {width})");
                return;
            }

            char[,] matrix = new char[width, height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    matrix[x, y] = rows[y][x];
                }
            }

            for (int x = 0; x < matrix.GetLength(0); x++)
            {
                for (int y = 0; y < matrix.GetLength(1); y++)
                {
                    GameObject prefab = GetObstaclePrefab(matrix[x, y]);

                    if (prefab == null)
                    {
                        continue;
                    }
#if UNITY_EDITOR
                    _blockedCells.Add(new Vector2Int(x, y));
                    var spawned = (GameObject)PrefabUtility.InstantiatePrefab(prefab, _obstaclesParent);
                    spawned.transform.localPosition = new Vector3(x, 0, y);
                    _spawnedObstacles.Add(spawned);
#endif
                }
            }

            MarkDirty();
        }

        [Button("Clear")]
        public void Clear()
        {
            _blockedCells.Clear();

            if (_spawnedObstacles == null)
            {
                return;
            }

            if (_spawnedObstacles.Count < 1)
            {
                return;
            }

            foreach (var v in _spawnedObstacles)
            {
                DestroyImmediate(v);
            }

            _spawnedObstacles.Clear();
            MarkDirty();
        }

        [Button("Fill")]
        public void Fill()
        {
            var fillText = string.Empty;

            for (int x = 0; x < _voxelsGenerator.matrixSize.y; x++)
            {
                for (int y = 0; y < _voxelsGenerator.matrixSize.x; y++)
                {
                    fillText += 'o';
                }

                fillText += "\n";
            }

            _matrixText = fillText;
        }

        private void MarkDirty()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(this);
                EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            }
#endif
        }

        private GameObject GetObstaclePrefab(char id)
        {
            foreach (var op in _obstacles)
            {
                if (op.id == id)
                {
                    return op.prefab;
                }
            }

            return null;
        }
    }
}
