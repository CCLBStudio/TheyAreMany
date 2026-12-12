using CCLBStudio.DependencyInjection;
using UnityEngine;

namespace CCLBStudio.RNG
{
    [CreateAssetMenu(fileName = "New Loot Table", menuName = "CCLB Studio/Loot/Table")]
    public partial class RngTable : ScriptableObject, IRngTable
    {
        public WeightedEntry[] Entries => entries;
        
        [Tooltip("The chance that this loot table will drop any loot when TryGetLoot is called. 1 = 100% chance, 0 = 0% chance.")]
        [SerializeField][Range(0f, 1f)] private float chanceToDrop = 1f;
        [SerializeField] private WeightedEntry[] entries;
        
        [Inject] private RngService rngService;

        public bool TryGetItem(out IRngItem item)
        {
            item = null;
            if(chanceToDrop <= 0f)
            {
                return false;
            }

            if (chanceToDrop >= 1f || Random.value <= chanceToDrop)
            {
                item = rngService.Pick(this);
                return true;
            }

            return false;
        }
    }
}