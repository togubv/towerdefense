using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TD
{
    public class SoundManager : MonoBehaviour
    {
        [SerializeField] private AudioLibrary _library;
        [SerializeField] private AudioSource _audioSourcePrefab;
        [SerializeField] private bool disabled = false;

        private Queue<AudioSource> _avialableSources;

        public void Play(string[] ids, Vector3 worldPos)
        {
            int randomIndex = Random.Range(0, ids.Length);
            Play(ids[randomIndex], worldPos);
        }

        public void Play(string id, Vector3 worldPos)
        {
            if (disabled)
            {
                return;
            }

            var clip = _library.GetClip(id);

            if (clip == null)
            {
                Debug.LogWarning($"Not found audio clip with id {id}");
                return;
            }

            AudioSource source = null;

            if (_avialableSources.Count > 0)
            {
                source = _avialableSources.Dequeue();
            }
            else
            {
                source = Instantiate(_audioSourcePrefab, transform);
            }

            source.transform.position = worldPos;
            source.PlayOneShot(clip);

            _ = DelayedDisableAudioSource(source, clip.length);
        }

        private void Awake()
        {
            _avialableSources = new Queue<AudioSource>();
        }

        private async UniTask DelayedDisableAudioSource(AudioSource source, float delay)
        {
            await UniTask.Delay((int)delay * 1000);

            _avialableSources.Enqueue(source);
        }
    }
}