namespace CCLBStudio.SmartWaves
{
    public interface IWaveRule
    {
        public bool IsEnemyAllowed(EnemyProfile enemy, ComputedWave wave);
    }
}