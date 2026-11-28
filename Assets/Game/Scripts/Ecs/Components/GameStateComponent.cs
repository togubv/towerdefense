using Leopotam.Ecs; 

namespace TD
{
    public struct GameStateComponent
    {
        public EcsEntity selectedBuilding;
        public bool hasSelectedBuilding;
        public bool isPlacement;
    }
}