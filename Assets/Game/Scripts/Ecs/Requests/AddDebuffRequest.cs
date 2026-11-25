using Leopotam.Ecs;

namespace TD
{
    public struct AddDebuffRequest
    {
        public EcsEntity target;
        public DebuffType debuffType;
        public float duration;
        public float value;
    }
}