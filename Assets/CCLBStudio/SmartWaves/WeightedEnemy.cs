using CCLBStudio.RNG;
using UnityEngine;

namespace CCLBStudio.SmartWaves
{
    public class WeightedEnemy : IRngItem
    {
        public EnemyProfile Profile { get; private set; }
        public float Weight { get; private set; }
        
        public WeightedEnemy(EnemyConfig enemyConfig, int waveIndex)
        {
            Profile = enemyConfig.Profile;
            Weight = enemyConfig.GetWeightForWave(waveIndex);
        }

        public string GetId()
        {
            return Profile.EnemyId.Id;
        }

        public GameObject Spawn(Vector3 position, Quaternion rotation)
        {
            throw new System.NotImplementedException();
        }
    }
}