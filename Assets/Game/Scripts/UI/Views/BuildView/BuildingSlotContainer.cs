using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TD
{
    public class BuildingSlotContainer : MonoBehaviour
    {
        public event Action<UIRequestType, string> EventClick;

        [SerializeField] private UIRequestType requestType;
        [SerializeField] private Button button;
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private Color notAvailableColor;

        public string id { get; private set; }
        public CurrencyAmount[] costs { get; private set; }

        public void Init(string id, CurrencyAmount[] costs, string title, Sprite icon)
        {
            this.id = id;
            titleText.text = title;
            iconImage.sprite = icon;
            SetCost(costs);
        }

        public void SetCost(CurrencyAmount[] costs)
        {
            this.costs = costs;
        }

        public void UpdateAvailable(int[] currencies)
        {
            bool isAvailable = CurrencyUtility.CanPurchase(currencies, costs);

            if (isAvailable)
            {
                iconImage.color = Color.white;
            }
            else
            {
                iconImage.color = notAvailableColor;
            }

            button.interactable = isAvailable;
        }
        
        private void ClickHandler()
        {
            EventClick?.Invoke(requestType, id);
        }

        private void OnEnable()
        {
            button.onClick.AddListener(ClickHandler);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(ClickHandler);
        }
    }
}
