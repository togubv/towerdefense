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
        public GameObject pathGhostPrefab;
        public GameObject pathGhostCornerPrefab;
        public Transform unitsParent;
        public Transform buildingsParent;
        public Transform projectilesParent;
        public Transform cameraTrans;
        public Transform pathGhostsParent;
        public CinemachineOrbitalFollow cinemachineOrbital;
        public float cameraSpeed = 10f;
        public float cameraRotateSpeed = 90f;
        public string startWaveId;
        public string[] baseBuildingIds;
        public TownUpgradeType[] baseTownUpgradeIds;
        public Vector2Int startCell;
        public Vector2Int destinationCell;
        public CurrencyAmount[] startCurrencies;

        [Header("Managers")]
        public ObjectClickInput objectClickInput;
        public InputReader inputReader;
        public SoundManager soundManager;
        public LevelGenerator levelGenerator;

        [Header("UI")]
        public Canvas canvas;
        public BarsUIView barsView;
        public GameUIView gameView;
        public BuildUIView buildView;
        public UpgradeUIView upgradeView;

        private EcsWorld _world;
        private EcsSystems _systems;
        private StaticDataProvider _staticData;

        private EcsEntity _gameStateEntity;
        private EcsEntity _cameraEntity;

        private GridManager _gridManager;
        private SpatialGrid _spatialGrid;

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

            _spatialGrid = new SpatialGrid(1f);

#if UNITY_EDITOR
            EcsWorldObserver.Create(_world);
            EcsSystemsObserver.Create(_systems);
#endif

            InitGameState();
            InitInputReader();
            InitUI(_staticData);

            objectClickInput.Init(_world, _gameStateEntity);

            _systems

                .Add(new UnitSpawnSystem(_gridManager, _spatialGrid))

                .Add(new PathUpdateSystem(_gameStateEntity))
                .Add(new SpatialGridUpdateSystem(_spatialGrid))

                .Add(new DebuffApplySystem())
                .Add(new DebuffDurationSystem())
                .Add(new DebuffStatsSystem())

                // UNITS
                .Add(new UnitViewSystem(unitPrefabs, unitsParent))
                .Add(new UnitMovementSystem())
                .Add(new UnitViewUpdateSystem(barsView))
                .Add(new UnitAnimationSystem())

                //TOWERS
                .Add(new TowerTargetsInRadiusUpdateSystem())
                .Add(new TowerSearchTargetSystem())
                .Add(new TowerAttackCooldownSystem())
                .Add(new TowerAttackSystem())

                // //PROJECTILES
                .Add(new ProjectileViewSystem(projectilesParent))
                .Add(new ProjectileMovementSystem(_spatialGrid))
                .Add(new ProjectileViewUpdateSystem())                

                .Add(new HealthSystem())

                // GAME
                .Add(new CurrencySystem(_gameStateEntity))
                .Add(new WaveSpawnSystem(_gridManager))
                .Add(new WavesUpdateSystem(gameView, _staticData, _gameStateEntity))

                .Add(new BuildRequestSystem(_gameStateEntity, _staticData))
                .Add(new TownUpgradeRequestSystem(_gameStateEntity, _staticData, buildView, gameView))
                .Add(new PlacementInitSystem(_staticData))
                .Add(new PlacementUpdateSystem(_gameStateEntity, _gridManager))
                .Add(new BuildSpawnSystem(_gridManager))
                .Add(new BuildingViewSystem(buildingsParent))
                .Add(new ObjectClickedSystem(upgradeView, _staticData, _gameStateEntity))
                .Add(new BuildingUpgradeSystem(_gameStateEntity))
                .Add(new BuildingSelectionSystem(_gameStateEntity))
                .Add(new CameraMovementSystem())

                .Add(new EffectSpawnSystem())

                // UI
                .Add(new InputProcessingUISystem())
                .Add(new HealthBarUpdateSystem(barsView))
                .Add(new CurrencyUpdateSystem(_gameStateEntity, gameView,
                    buildView, upgradeView))

                .Add(new AudioSystem(soundManager))
                ;

            _systems.Init();

            _gridManager.AddBlockCells(levelGenerator.blockedCells.ToArray());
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

            var townUpgrades = new List<TownUpgradePoolData>();
            foreach (var b in baseTownUpgradeIds)
            {
                townUpgrades.Add(staticData.GetTownUpgradeData(b));
            }

            buildView.InitBuildings(baseBuildings.ToArray());
            buildView.InitTownUpgrades(townUpgrades.ToArray());
        }

        private void InitGameState()
        {
            _gameStateEntity = _world.NewEntity();

            ref var state = ref _gameStateEntity.Get<GameStateComponent>();
            state.hasSelectedBuilding = false;
            state.isPlacement = false;

            _gameStateEntity.Get<PlayerCurrencyComponent>() =
                new PlayerCurrencyComponent
                {
                    amount = new int[(int)CurrencyType.Count]
                };

            _gameStateEntity.Get<WaveComponent>();

            _gameStateEntity.Get<LevelPathGhostComponent>() = new LevelPathGhostComponent
            {
                ghostPrefab = pathGhostPrefab,
                ghostCornerPrefab = pathGhostCornerPrefab,
                ghostsParent = pathGhostsParent,
                ghosts = new List<GameObject>()
            };

            _gameStateEntity.Get<TownUpgradesComponent>() = new TownUpgradesComponent
            {
                upgrades = new List<TownUpgradeData>()
            };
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
