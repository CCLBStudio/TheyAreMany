using System.Collections.Generic;
using System.Linq;
using CCLBStudio.RNG;

namespace CCLBStudio.SmartWaves
{
    public class EnemyLootTable : IRngTable
    {
        public WeightedEntry[] Entries { get; private set; }
        
        public EnemyLootTable(List<WeightedEnemy> weightedEnemies)
        {
            Rebuild(weightedEnemies);
        }

        public void Rebuild(List<WeightedEnemy> weightedEnemies)
        {
            Entries = weightedEnemies.Select(e => new WeightedEntry
            {
                item = e,
                weight = e.Weight
            }).ToArray();
        }
    }
}