using CCLBStudio.EventBus;
using Game.Damage;

namespace Game.Enemies
{
    public readonly struct EnemyDamagedEvent : IEvent
    {
        public IDamageContext DamageContext { get; }
        public EnemyDamagedEvent(IDamageContext damageContext)
        {
            DamageContext = damageContext;
        }
    }
    
    public readonly struct EnemyKilledEvent : IEvent
    {
        public IDamageContext DamageContext { get; }
        public EnemyKilledEvent(IDamageContext damageContext)
        {
            DamageContext = damageContext;
        }
    }
}