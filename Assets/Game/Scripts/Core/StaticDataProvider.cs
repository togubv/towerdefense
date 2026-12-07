using System.Collections.Generic;
using UnityEngine;

namespace TD
{
    public class StaticDataProvider
    {
        private Dictionary<string, BuildingPoolData> _buildings = new ();
        private Dictionary<string, TownUpgradePoolData> _townUpgrades = new ();
        private Dictionary<string, MobPoolData> _mobs = new ();
        private Dictionary<string, WavesPoolData> _waves = new ();

        public void Init()  
        {
            _buildings = LoadResources<BuildingPoolData>("Data/Buildings");
            _townUpgrades = LoadResources<TownUpgradePoolData>("Data/TownUpgrades");
            _mobs = LoadResources<MobPoolData>("Data/Mobs");
            _waves = LoadResources<WavesPoolData>("Data/Waves");
        }

        public BuildingPoolData GetBuildingData(string id)
        {
            if (_buildings.TryGetValue(id, out var d))
            {
                return d;
            }

            ShowError(id);
            return null;
        }

        public TownUpgradePoolData GetTownUpgradeData(TownUpgradeType upgradeType)
        {
            if (_townUpgrades.TryGetValue(upgradeType.ToString(), out var d))
            {
                return d;
            }

            ShowError(upgradeType.ToString());
            return null;
        }

        public MobPoolData GetMobData(string id)
        {
            if (_mobs.TryGetValue(id, out var d))
            {
                return d;
            }

            ShowError(id);
            return null;
        }

        public WavesPoolData GetWaveData(string id)
        {
            if (_waves.TryGetValue(id, out var d))
            {
                return d;
            }

            ShowError(id);
            return null;
        }

        private void ShowError(string id)
        {
            Debug.LogError($"Data with id {id} not found!");
        }

        private Dictionary<string, T> LoadResources<T>(string path)
            where T : ScriptableObject
        {
            var result = new Dictionary<string, T>();

            var assets = Resources.LoadAll<T>(path);

            foreach (var asset in assets)
            {
                result.Add(asset.name, asset);
            }

            return result;
        }
    }
}