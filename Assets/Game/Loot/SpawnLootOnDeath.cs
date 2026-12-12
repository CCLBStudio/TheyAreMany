using CCLBStudio.RNG;
using Game.Damage;
using UnityEngine;

namespace Game.Loot
{
    public class SpawnLootOnDeath : MonoBehaviour
    {
        [SerializeField] private RngTable rngTable;

        private void Start()
        {
            if(!TryGetComponent(out IHealth health))
            {
                Debug.LogError($"IHealth component not found on root {transform.root.name}.");
                return;
            }
            
            health.OnDeath -= SpawnLoot;
            health.OnDeath += SpawnLoot;
        }
        
        private void SpawnLoot(IDamageContext damageContext)
        {
            if(!rngTable)
            {
                Debug.LogError($"{nameof(RngTable)} is not assigned.");
                return;
            }
            
            if(!rngTable.TryGetItem(out var item) || item == null)
            {
                return;
            }
            
            Vector3 pos = transform.position;
            pos.y = 0f;
            item.Spawn(pos, Quaternion.identity);
        }
    }
}