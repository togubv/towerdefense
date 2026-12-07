using Leopotam.Ecs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TD
{
    public class GameUIView : UIView
    {
        [SerializeField] private TMP_Text livesText;
        [SerializeField] private GameObject nextWaveContainer;
        [SerializeField] private Button nextWaveButton;
        [SerializeField] private CurrencyContainer[] _currencyContainers;
        [SerializeField] private TMP_Text goldIncomeText;

        private EcsWorld _world;

        public void Init(EcsWorld world)
        {
            _world = world;
        }

        public void SetCurrenciesValues(CurrencyAmount[] amount)
        {
            foreach (var a in amount)
            {
                SetCurrencyValue(a.currency, a.value);
            }
        }

        public void SetCurrencyValue(CurrencyType currency, int value)
        {
            if (currency == CurrencyType.Lives)
            {
                livesText.text = $"{value}\nLives";
            }
            else
            {
                var container = GetCurrencyContainer(currency);
                container.SetValue(value);
            }
        }

        public void SetGoldIncomeValue(int value)
        {
            goldIncomeText.text = $"Income: {value}";
        }

        public void ShowNextWaveContainer()
        {
            nextWaveContainer.SetActive(true);
        }

        private void NextWaveButtonHandler()
        {
            nextWaveContainer.SetActive(false);
            var clickEntity = _world.NewEntity();
            ref var nextWave = ref clickEntity.Get<ClickUIRequest>();
            nextWave.requestType = UIRequestType.NextWave;
        }

        protected override void AddHandlers()
        {
            base.AddHandlers();

            nextWaveButton.onClick.AddListener(NextWaveButtonHandler);
        }

        protected override void RemoveHandlers()
        {
            base.RemoveHandlers();

            nextWaveButton.onClick.RemoveListener(NextWaveButtonHandler);
        }

        private CurrencyContainer GetCurrencyContainer(CurrencyType currency)
        {
            foreach (var c in _currencyContainers)
            {
                if (c.GetCurrencyType() == currency)
                {
                    return c;
                }
            }

            return null;
        }
    }
}
