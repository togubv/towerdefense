using System.Collections.Generic;
using UnityEngine;

namespace TD
{
    public struct LevelPathGhostComponent
    {
        public GameObject ghostPrefab;
        public GameObject ghostCornerPrefab;
        public Transform ghostsParent;
        public List<GameObject> ghosts;
    }
}