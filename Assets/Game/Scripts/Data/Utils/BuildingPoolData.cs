using UnityEngine;

namespace TD
{
    [CreateAssetMenu(fileName = "BuildingPoolData", menuName = "Data/Building")]
    public class BuildingPoolData : ScriptableObject
    {
        [SerializeField] private BuildingView _prefab;
        [SerializeField] private ProjectileView _projectilePrefab;
        [SerializeField] private ParticleSystem _projectileDeathEffectPrefab;
        [SerializeField] private string _title;
        [SerializeField] private string _description;
        [SerializeField] private Sprite _icon;
        [SerializeField] private CurrencyAmount[] _costs;
        [SerializeField] private BuildingUpgradeData[] _upgrades;

        [Header("Stats")]
        [SerializeField] private float _attackPerSeconds = 1f;
        [SerializeField] private float _attackRange = 3f;
        [SerializeField] private float _attackAoeRadius = 0f;
        [SerializeField] private DebuffData[] _projectileDebuffs;

        [Header("Audio")]
        [SerializeField] private string[] _shootSounds;

        public string id => name;
        public BuildingView prefab => _prefab;
        public ProjectileView projectilePrefab => _projectilePrefab;
        public ParticleSystem projectileDeathEffectPrefab => _projectileDeathEffectPrefab;
        public string title => _title;
        public string description => _description;
        public Sprite icon => _icon;
        public CurrencyAmount[] costs => _costs;
        public BuildingUpgradeData[] upgrades => _upgrades;

        public float attackPerSeconds => _attackPerSeconds;
        public float attackRange => _attackRange;
        public float attackAoeRadius => _attackAoeRadius;
        public DebuffData[] projectileDebuffs => _projectileDebuffs;

        public string[] shootSounds => _shootSounds;
    }
}