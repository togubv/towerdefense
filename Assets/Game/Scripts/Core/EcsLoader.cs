using UnityEngine;
using Leopotam.Ecs;
using System.Collections.Generic;
using Unity.Cinemachine;


#if UNITY_EDITOR
using Leopotam.Ecs.UnityIntegration;
#endif

namespace TD
{
    public class EcsLoader : MonoBehaviour
    {
        public VoxelsGenerator voxelsGenerator;
        public UnitView[] unitPrefabs;
        public Transform unitsParent;
        public Transform buildingsParent;
        public Transform projectilesParent;
        public Transform cameraTrans;
        public CinemachineOrbitalFollow cinemachineOrbital;
        public float cameraSpeed = 10f;
        public float cameraRotateSpeed = 90f;
        public string startWaveId;
        public string[] baseBuildingIds;
        public Vector2Int startCell;
        public Vector2Int destinationCell;
        public CurrencyAmount[] startCurrencies;

        [Header("Managers")]
        public ObjectClickInput objectClickInput;
        public InputReader inputReader;

        [Header("UI")]
        public Canvas canvas;
        public BarsUIView barsView;
        public GameUIView gameView;
        public BuildUIView buildView;
        public UpgradeUIView upgradeView;

        private EcsWorld _world;
        private EcsSystems _systems;
        private StaticDataProvider _staticData;

        private EcsEntity _playerEntity;
        private EcsEntity _gameStateEntity;
        private EcsEntity _cameraEntity;

        private GridManager _gridManager;

        private void Start()
        {
            _world = new EcsWorld();
            _systems = new EcsSystems(_world);

            _staticData = new StaticDataProvider();
            _staticData.Init();

            _gridManager = new GridManager(
                _world,
                voxelsGenerator.matrixSize.x,
                voxelsGenerator.matrixSize.y,
                startCell,
                destinationCell);

#if UNITY_EDITOR
            EcsWorldObserver.Create(_world);
            EcsSystemsObserver.Create(_systems);
#endif

            InitPlayer();
            InitGameState();
            InitInputReader();
            InitUI(_staticData);

            objectClickInput.Init(_world, _gameStateEntity);

            _systems

                .Add(new UnitSpawnSystem(_world, _gridManager))

                .Add(new PathUpdateSystem(destinationCell))

                .Add(new DebuffApplySystem(_world))
                .Add(new DebuffDurationSystem())
                .Add(new DebuffStatsSystem())

                // UNITS
                .Add(new UnitViewSystem(unitPrefabs, unitsParent))
                .Add(new UnitMovementSystem(_world))
                .Add(new UnitViewUpdateSystem(barsView))
                .Add(new UnitAnimationSystem())

                //TOWERS
                .Add(new TowerTargetsInRadiusUpdateSystem())
                .Add(new TowerSearchTargetSystem())
                .Add(new TowerAttackCooldownSystem())
                .Add(new TowerAttackSystem(_world))

                // //PROJECTILES
                .Add(new ProjectileViewSystem(projectilesParent))
                .Add(new ProjectileMovementSystem(_world))
                .Add(new ProjectileViewUpdateSystem())                

                .Add(new HealthSystem(_world))

                // GAME
                .Add(new CurrencySystem(_world, _playerEntity))
                .Add(new WaveSpawnSystem(_world, _gridManager))
                .Add(new WavesUpdateSystem(_world, gameView, _staticData))

                .Add(new BuildRequestSystem(_world, _playerEntity, _gameStateEntity, _staticData))
                .Add(new PlacementInitSystem(_world, _staticData))
                .Add(new PlacementUpdateSystem(_world, _playerEntity, _gameStateEntity, _gridManager))
                .Add(new BuildSpawnSystem(_world, _gridManager))
                .Add(new BuildingViewSystem(_world, buildingsParent))
                .Add(new ObjectClickedSystem(_world, upgradeView, _staticData, _playerEntity))
                .Add(new BuildingUpgradeSystem(_world, _playerEntity))
                .Add(new BuildingSelectionSystem(_gameStateEntity))
                .Add(new CameraMovementSystem())

                // UI
                .Add(new InputProcessingUISystem(_world))
                .Add(new HealthBarUpdateSystem(barsView))
                .Add(new CurrencyUpdateSystem(_playerEntity, gameView,
                buildView, upgradeView))
                ;

            _systems.Init();

            AddDebugCurrencies();
            AddLevelLives(30);
            StartWave();
        }

        private void InitUI(StaticDataProvider staticData)
        {
            gameView.Init(_world);
            barsView.Init();
            barsView.InitCanvas(canvas);
            buildView.Init(_world);
            upgradeView.Init(_world);
            upgradeView.InitCanvas(canvas);

            var baseBuildings = new List<BuildingPoolData>();
            foreach (var b in baseBuildingIds)
            {
                baseBuildings.Add(staticData.GetBuildingData(b));
            }

            buildView.InitSlots(baseBuildings.ToArray());
        }

        private void InitPlayer()
        {
            _playerEntity = _world.NewEntity();

            _playerEntity.Get<PlayerCurrencyComponent>() =
                new PlayerCurrencyComponent
                {
                    amount = new int[(int)CurrencyType.Count]
                };
        }

        private void InitGameState()
        {
            _gameStateEntity = _world.NewEntity();
            ref var state = ref _gameStateEntity.Get<GameStateComponent>();
            state.hasSelectedBuilding = false;
            state.isPlacement = false;

            _gameStateEntity.Get<WaveComponent>();
        }

        private void InitInputReader()
        {
            _cameraEntity = _world.NewEntity();

            ref var cameraMovement = ref _cameraEntity.Get<CameraMovementComponent>();
            cameraMovement.trans = cameraTrans;
            cameraMovement.speed = cameraSpeed;
            cameraMovement.rotateSpeed = cameraRotateSpeed;
            cameraMovement.orbitalFollow = cinemachineOrbital;

            inputReader.Init(_cameraEntity);
        }

        private void AddLevelLives(int value)
        {
            var addingEntity = _world.NewEntity();
            ref var adding = ref addingEntity.Get<IncreaseCurrencyCommand>();
            adding.amount = new CurrencyAmount[]
                {
                    new() { currency = CurrencyType.Lives, value = value }
                };
        }

        private void AddDebugCurrencies()
        {
            if (startCurrencies == null || startCurrencies.Length == 0)
            {
                return;
            }

            var addingEntity = _world.NewEntity();
            ref var adding = ref addingEntity.Get<IncreaseCurrencyCommand>();
            adding.amount = startCurrencies;
        }

        private void StartWave()
        {
            var waveData = _staticData.GetWaveData(startWaveId);
            var waveMobs = waveData.mobs[0];
            var mobData = _staticData.GetMobData(waveMobs.mobId);

            var waveEntity = _world.NewEntity();
            ref var wave = ref waveEntity.Get<WaveSpawnComponent>();
            wave.mobData = mobData;
            wave.spawnPeriod = waveMobs.spawnPeriod;
            wave.amount = waveMobs.amount;
            wave.spawnedValue = 0;
            wave.spawnPeriodTimer = 0f;

            ref var waveComponent = ref _gameStateEntity.Get<WaveComponent>();
            waveComponent.wavesId = startWaveId;
            waveComponent.waveIndex = 0;
            waveComponent.mobId  = waveMobs.mobId;
            waveComponent.mobsAmount = waveMobs.amount;
        }

        private void Update()
        {
            _systems.Run();
        }

        private void OnDestroy()
        {
            _systems.Destroy();
            _world.Destroy();
        }
    }
}
