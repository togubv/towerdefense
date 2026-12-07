using UnityEngine;

namespace TD
{
    [CreateAssetMenu(fileName = "TownUpgradePoolData", menuName = "Data/TownUpgrade")]
    public class TownUpgradePoolData : ScriptableObject
    {
        [SerializeField] private string _title;
        [SerializeField] private Sprite _icon;
        [SerializeField] private TownUpgradeType _upgradeType;
        [Header("Cost")]
        [SerializeField] private int _baseGoldCost;
        [SerializeField] private float _goldCostMultiplier;

        public string title => _title;
        public Sprite icon => _icon;
        public TownUpgradeType upgradeType => _upgradeType;
        public int baseGoldCost => _baseGoldCost;
        public float goldCostMultiplier => _goldCostMultiplier;

        public CurrencyAmount[] GetBaseCostValue()
        {
            return new CurrencyAmount[]
                {
                    new CurrencyAmount()
                    {
                        currency = CurrencyType.Gold,
                        value = _baseGoldCost
                    }
                };
        }
    }
}