using System;
using UnityEngine;

namespace CCLBStudio.SmartWaves
{
    [CreateAssetMenu(fileName = "NewWaveEnemyProfile", menuName = "CCLB Studio/SmartWaves/Enemy Profile")]
    public class EnemyProfile : ScriptableObject
    {
        public int Cost => cost;
        public EnemyId EnemyId => enemyId;
        public EnemyCategoryId Category => category;
        public IEnemyProvider Provider => provider;
        public IEnemyInfos Infos => infos;
        
        [Min(1f)] [SerializeField] private int cost = 1;
        [SerializeField] private EnemyId enemyId;
        [SerializeField] private EnemyCategoryId category;
        [SerializeReference] private IEnemyProvider provider;
        [SerializeReference] private IEnemyInfos infos;
        
        public GameObject Provide()
        {
            return provider == null ? throw new NullReferenceException("EnemyProfile provider is null. Please assign a valid IEnemyProvider.") : provider.Provide();
        }
    }
}
