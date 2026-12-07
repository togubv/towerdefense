using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Leopotam.Ecs;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace TD
{
    public class BuildUIView : MonoBehaviour
    {
        [Header("Buildings")]
        [SerializeField] private BuildingSlotContainer _slotContainerPrefab;
        [SerializeField] private Transform _slotsParent;
        [SerializeField] private RectTransform _buildingsContainerRectT;
        [SerializeField] private Button _showBuildingsButton;
        [SerializeField] private Button _hideBuildingsButton;
        [SerializeField] private float _moveBuidlingsContainerDuration = 0.5f;

        [Header("Town upgrades")]
        [SerializeField] private BuildingSlotContainer _townUpgradeContainerPrefab;
        [SerializeField] private Transform _townUpgradesParent;
        [SerializeField] private RectTransform _townUpgradesContainerRectT;
        [SerializeField] private Button _showTownUpgradesButton;
        [SerializeField] private Button _hidetownUpgradesButton;
        [SerializeField] private float _movetownUpgradesContainerDuration = 0.5f;

        private CancellationTokenSource _buidlingsContainerCts;
        private CancellationTokenSource _townUpgradesContainerCts;
        private Vector3 _buildingsContainerBasePos;
        private Vector3 _townUpgradesContainerBasePos;

        private List<BuildingSlotContainer> _buildingSlots;
        private List<BuildingSlotContainer> _townUpgrades;

        private EcsWorld _world;

        public void Init(EcsWorld world)
        {
            _world = world;
            _buildingSlots = new List<BuildingSlotContainer>();
            _townUpgrades = new List<BuildingSlotContainer>();

            _buildingsContainerBasePos = _buildingsContainerRectT.anchoredPosition;
            _townUpgradesContainerBasePos = _townUpgradesContainerRectT.anchoredPosition;
        }

        public void InitBuildings(BuildingPoolData[] buildings)
        {
            foreach (var b in buildings)
            {
                var spawnedSlot = Instantiate(_slotContainerPrefab, _slotsParent);
                spawnedSlot.Init(b.id, b.costs, b.title, b.icon);
                _buildingSlots.Add(spawnedSlot);

                spawnedSlot.EventClick += ButtonClickHandler;
            }
        }

        public void InitTownUpgrades(TownUpgradePoolData[] upgrades)
        {
            foreach (var u in upgrades)
            {
                var spawnedSlot = Instantiate(_townUpgradeContainerPrefab, _townUpgradesParent);
                spawnedSlot.Init(u.upgradeType.ToString(), u.GetBaseCostValue(), u.title, u.icon);
                _townUpgrades.Add(spawnedSlot);

                spawnedSlot.EventClick += ButtonClickHandler;
            }
        }

        public void UpdateCostAvailables(int[] amounts)
        {
            foreach (var b in _buildingSlots)
            {
                b.UpdateAvailable(amounts);
            }

            foreach (var tu in _townUpgrades)
            {
                tu.UpdateAvailable(amounts);
            }
        }

        public void SetTownUpgradeCosts(string id, CurrencyAmount[] costs)
        {
            foreach (var tu in _townUpgrades)
            {
                if (tu.id == id)
                {
                    tu.SetCost(costs);
                    return;
                }
            }
        }

        private void ShowBuildingsHandler()
        {
            DisposeCancellationToken(_buidlingsContainerCts);
            _buidlingsContainerCts = new CancellationTokenSource();
            _ = ShowBuildingsContainer(_buidlingsContainerCts);
        }

        private void HideBuildingsHandler()
        {
            DisposeCancellationToken(_buidlingsContainerCts);
            _buidlingsContainerCts = new CancellationTokenSource();
            _ = HideBuildingsContainer(_buidlingsContainerCts);
        }

        private void ShowTownUpgradesHandler()
        {
            DisposeCancellationToken(_townUpgradesContainerCts);
            _townUpgradesContainerCts = new CancellationTokenSource();
            _ = ShowTownUpgradesContainer(_townUpgradesContainerCts);
        }

        private void HideTownUpgradesHandler()
        {
            DisposeCancellationToken(_townUpgradesContainerCts);
            _townUpgradesContainerCts = new CancellationTokenSource();
            _ = HideTownUpgradesContainer(_townUpgradesContainerCts);
        }

        private void ButtonClickHandler(UIRequestType requestType, string id)
        {
            var requestEntity = _world.NewEntity();
            ref var request = ref requestEntity.Get<ClickUIRequest>();
            request.requestType = requestType;
            request.id = id;
        }

        private void OnDestroy()
        {
            foreach (var b in _buildingSlots)
            {
                b.EventClick -= ButtonClickHandler;
            }

            foreach (var tu in _townUpgrades)
            {
                tu.EventClick -= ButtonClickHandler;
            }

            DisposeCancellationToken(_buidlingsContainerCts, true);
            _buidlingsContainerCts = null;

            DisposeCancellationToken(_townUpgradesContainerCts, true);
            _townUpgradesContainerCts = null;
        }

        private void OnEnable()
        {
            AddHandlers();
        }

        private void OnDisable()
        {
            RemoveHandlers();
        }

        private void AddHandlers()
        {
            _showBuildingsButton.onClick.AddListener(ShowBuildingsHandler);
            _hideBuildingsButton.onClick.AddListener(HideBuildingsHandler);
            _showTownUpgradesButton.onClick.AddListener(ShowTownUpgradesHandler);
            _hidetownUpgradesButton.onClick.AddListener(HideTownUpgradesHandler);
        }

        private void RemoveHandlers()
        {
            _showBuildingsButton.onClick.RemoveListener(ShowBuildingsHandler);
            _hideBuildingsButton.onClick.RemoveListener(HideBuildingsHandler);
            _showTownUpgradesButton.onClick.RemoveListener(ShowTownUpgradesHandler);
            _hidetownUpgradesButton.onClick.RemoveListener(HideTownUpgradesHandler);
        }

        private async UniTask ShowBuildingsContainer(CancellationTokenSource cts)
        {
            _showBuildingsButton.gameObject.SetActive(false);
            _hideBuildingsButton.gameObject.SetActive(true);

            await _buildingsContainerRectT.DOAnchorPos(_buildingsContainerBasePos,
                _moveBuidlingsContainerDuration)
                .ToUniTask(cancellationToken: cts.Token);

            DisposeCancellationToken(cts);
        }

        private async UniTask HideBuildingsContainer(CancellationTokenSource cts)
        {
            _hideBuildingsButton.gameObject.SetActive(false);
            _showBuildingsButton.gameObject.SetActive(true);

            var movePos = _buildingsContainerBasePos;
            movePos.y -= _buildingsContainerRectT.rect.height;

            await _buildingsContainerRectT.DOAnchorPos(movePos,
                _moveBuidlingsContainerDuration)
                .ToUniTask(cancellationToken: cts.Token);

            DisposeCancellationToken(cts);
        }

        private async UniTask ShowTownUpgradesContainer(CancellationTokenSource cts)
        {
            _showTownUpgradesButton.gameObject.SetActive(false);
            _hidetownUpgradesButton.gameObject.SetActive(true);

            await _townUpgradesContainerRectT.DOAnchorPos(_townUpgradesContainerBasePos,
                _movetownUpgradesContainerDuration)
                .ToUniTask(cancellationToken: cts.Token);

            DisposeCancellationToken(cts);
        }

        private async UniTask HideTownUpgradesContainer(CancellationTokenSource cts)
        {
            _hidetownUpgradesButton.gameObject.SetActive(false);
            _showTownUpgradesButton.gameObject.SetActive(true);

            var movePos = _townUpgradesContainerBasePos;
            movePos.x += _townUpgradesContainerRectT.rect.width;

            await _townUpgradesContainerRectT.DOAnchorPos(movePos,
                _movetownUpgradesContainerDuration)
                .ToUniTask(cancellationToken: cts.Token);

            DisposeCancellationToken(cts);
        }

        private void DisposeCancellationToken(CancellationTokenSource cts, bool dispose = false)
        {
            cts?.Cancel();

            if (dispose)
            {
                cts?.Dispose();
            }
        }
    }
}
