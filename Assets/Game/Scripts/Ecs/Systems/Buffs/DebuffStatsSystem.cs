using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public class DebuffStatsSystem : IEcsRunSystem
    {
        private readonly EcsFilter<DebuffChangedEvent, UnitMovement> _units;
        private readonly EcsFilter<ActiveDebuffComponent> _debuffs;

        public void Run()
        {
            foreach (var i in _units)
            {
                var unit = _units.GetEntity(i);
                ref var movement = ref _units.Get2(i);
                float multiplier = 1f;

                foreach (var k in _debuffs)
                {
                    ref var debuff = ref _debuffs.Get1(k);

                    if (debuff.target.Equals(unit) == false)
                    {
                        continue;
                    }

                    if (debuff.type == DebuffType.Slow)
                    {
                        multiplier = Mathf.Min(multiplier, debuff.value);
                    }
                }

                movement.multiplierSpeed = multiplier;

                unit.Del<DebuffChangedEvent>();
            }
        }
    }
}