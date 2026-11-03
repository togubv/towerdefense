namespace TD
{
    public struct WaveSpawnComponent
    {
        public MobPoolData mobData;
        public int amount;
        public float spawnPeriod;

        public float spawnPeriodTimer;
        public int spawnedValue;
    }
}