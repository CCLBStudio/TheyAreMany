using System;

namespace CCLBStudio.SmartWaves
{
    [Serializable]
    public class LimitedEnemy : IWaveRule
    {
        public EnemyProfile limitedEnemy;
        public int maxCount;

        public bool IsEnemyAllowed(EnemyProfile enemy, ComputedWave wave)
        {
            if (enemy != limitedEnemy)
            {
                return true;
            }

            var e = wave.GetEnemy(limitedEnemy);
            return (e?.count ?? 0) < maxCount;
        }
    }
}