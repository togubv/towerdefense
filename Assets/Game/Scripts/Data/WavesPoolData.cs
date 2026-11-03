using UnityEngine;

namespace TD
{
    [CreateAssetMenu(fileName = "Waves", menuName = "Data/Waves")]
    public class WavesPoolData : ScriptableObject
    {
        [SerializeField] private WaveMobsData[] _mobs;

        public string id => name;
        public WaveMobsData[] mobs => _mobs;
    }
}
