using UnityEngine;

namespace TD
{
    public struct UnitMovement
    {
        public Vector2Int[] path;
        public int pathIndex;
        public float speed;
        public float multiplierSpeed;
        public bool isReturn;
    }
}