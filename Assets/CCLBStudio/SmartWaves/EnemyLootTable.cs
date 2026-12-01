using System.Collections.Generic;
using System.Linq;
using CCLBStudio.Loot;

namespace CCLBStudio.SmartWaves
{
    public class EnemyLootTable : ILootTable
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
                loot = e,
                weight = e.Weight
            }).ToArray();
        }
    }
}