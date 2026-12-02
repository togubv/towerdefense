using System.Collections.Generic;
using Leopotam.Ecs;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TD
{
    /// <summary>
    /// Обновляет позицию превью постройки, при клике создает запрос на постройку и тратит стоимость.
    /// </summary>
    public class PlacementUpdateSystem : IEcsRunSystem, IEcsInitSystem
    {
        private readonly EcsFilter<PlacementPreviewComponent> _previews;
        private readonly EcsFilter<GroundClickedEvent> _groundClick;

        private readonly EcsWorld _world;
        private readonly EcsEntity _gameStateEntity;
        private readonly GridManager _gridManager;
        private Camera _mainCamera;
        private readonly int _layerMask = (1 << 8) | (1 << 9) | (1 << 10);

        private float _lastPreviewHeightValue;
        private bool _hasLastPreviewHeightValue;

        public PlacementUpdateSystem(EcsEntity gameStateEntity,
            GridManager gridManager)
        {
            _gameStateEntity = gameStateEntity;
            _gridManager = gridManager;
        }

        public void Init()
        {
            _mainCamera = Camera.main;
        }

        public void Run()
        {
            if (_previews.IsEmpty())
            {
                return;
            }

            foreach (var i in _previews)
            {
                ref var preview = ref _previews.Get1(i);

                Ray ray = _mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

                if (Physics.Raycast(ray, out RaycastHit hit, 100f, _layerMask))
                {
                    Vector3 targetPosition = hit.point;

                    var layer = hit.collider.gameObject.layer;

                    if (layer == 8)
                    {
                        _lastPreviewHeightValue = targetPosition.y;
                        _hasLastPreviewHeightValue = true;
                        targetPosition.x = Mathf.Round(targetPosition.x);
                        targetPosition.z = Mathf.Round(targetPosition.z);

                        if (preview.previewTrans != null)
                        {
                            preview.previewTrans.position = targetPosition;
                            preview.view.SetUnplaceableState(false);
                        }

                        foreach (var k in _groundClick)
                        {
                            var possibleBlockedCells = new HashSet<Vector2Int>(_gridManager.blockedCells)
                            {
                                new ((int)targetPosition.x, (int)targetPosition.z)
                            };

                            var path = GridPathfinder.FindPath(
                                _gridManager.startCell,
                                _gridManager.destinationCell,
                                _gridManager.cellsWidth,
                                _gridManager.cellsHeight,
                                possibleBlockedCells
                                );

                            if (path == null || path.Count < 1)
                            {
                                _groundClick.GetEntity(k).Destroy();
                                Debug.Log("CANT PLACE! (BLOCK PATH)");
                                continue;
                            }

                            ref var groundClick = ref _groundClick.Get1(k);

                            var requestEntity = _world.NewEntity();
                            ref var buildRequest = ref requestEntity.Get<BuildStructureRequest>();
                            buildRequest.worlsPos = targetPosition;
                            buildRequest.data = preview.data;

                            bool disablePlacementState = true;

                            if (preview.data.costs != null)
                            {
                                var playerCurrency = _gameStateEntity.Get<PlayerCurrencyComponent>();
                                if (CurrencyUtility.CanPurchase(playerCurrency, preview.data.costs))
                                {
                                    var changeCurrencyEntity = _world.NewEntity();
                                    ref var changeCurrency = ref changeCurrencyEntity.Get<DecreaseCurrencyCommand>();
                                    changeCurrency.amount = preview.data.costs;
                                }

                                if (CurrencyUtility.CanPurchase(playerCurrency, preview.data.costs, 2))
                                {
                                    ContinuePlacement(preview.data.id);
                                    disablePlacementState = false;
                                }
                            }
                            else
                            {
                                ContinuePlacement(preview.data.id);
                                disablePlacementState = false;
                            }

                            StopPlacement(preview.previewTrans.gameObject, disablePlacementState);
                            _previews.GetEntity(i).Destroy();
                            _groundClick.GetEntity(k).Destroy();
                            continue;
                        }
                    }
                    else
                    {
                        SetUnplaceableState(preview, targetPosition);
                    }

                    if (Mouse.current.rightButton.wasPressedThisFrame)
                    {
                        StopPlacement(preview.previewTrans.gameObject, true);
                        _previews.GetEntity(i).Destroy();
                    }
                }
                else
                {
                    if (preview.previewTrans != null)
                    {
                        preview.view.SetUnplaceableState(true);
                    }

                    if (Mouse.current.leftButton.wasPressedThisFrame)
                    {
                        Debug.Log("CANT PLACE!");
                    }
                }
            }
        }

        private void SetUnplaceableState(PlacementPreviewComponent preview, Vector3 pos)
        {
            if (preview.previewTrans != null)
            {
                var newPos = pos;

                if (_hasLastPreviewHeightValue)
                {
                    newPos = new Vector3(pos.x, _lastPreviewHeightValue, pos.z);
                }

                preview.previewTrans.position = newPos;
                preview.view.SetUnplaceableState(true);
            }

            foreach (var k in _groundClick)
            {
                _groundClick.GetEntity(k).Destroy();
            }
        }

        private void StopPlacement(GameObject preview, bool disablePlacementState)
        {
            Object.Destroy(preview);

            if (disablePlacementState)
            {
                _gameStateEntity.Get<GameStateComponent>().isPlacement = false;
            }
        }

        private void ContinuePlacement(string buildingId)
        {
            var continueBuildingEntity = _world.NewEntity();
            ref var continueBuilding = ref continueBuildingEntity.Get<StartPlacementRequest>();
            continueBuilding.buildingId = buildingId;
            _gameStateEntity.Get<GameStateComponent>().isPlacement = true;
        }
    }
}