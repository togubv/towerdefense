using UnityEngine;

namespace TD
{
    [CreateAssetMenu(fileName = "AudioLibrary", menuName = "Data/Singletones/AudioLibrary")]
    public class AudioLibrary : ScriptableObject
    {
        [SerializeField] private AudioClipData[] clips;

        public AudioClip GetClip(string id)
        {
            foreach (var c in clips)
            {
                if (c.id == id)
                {
                    return c.clip;
                }
            }

            return null;
        }
    }
}