using Leopotam.Ecs;

namespace TD
{
    public class AudioSystem : IEcsRunSystem
    {
        private readonly EcsFilter<AudioEventComponent> _filter;
        private readonly SoundManager _soundManager;

        public AudioSystem(SoundManager soundManager)
        {
            _soundManager = soundManager;
        }

        public void Run()
        {
            foreach (var i in _filter)
            {
                ref var audio = ref _filter.Get1(i);

                _soundManager.Play(audio.ids, audio.position);

                _filter.GetEntity(i).Destroy();
            }
        }
    }
}