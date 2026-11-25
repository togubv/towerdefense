using Leopotam.Ecs;

namespace TD
{
    public struct ActiveDebuffComponent
    {
        public EcsEntity target;
        public DebuffType type;
        public float remainingTime;
        public float value;
    }
}