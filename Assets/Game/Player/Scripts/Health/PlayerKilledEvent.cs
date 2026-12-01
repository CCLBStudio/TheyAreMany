using CCLBStudio.EventBus;
using Game.Damage;

namespace Game.Player.Health
{
    public struct PlayerKilledEvent : IEvent
    {
        public PlayerFacade Player { get; }
        public IDamageContext DamageContext { get; }
        public PlayerKilledEvent(PlayerFacade player, IDamageContext context)
        {
            Player = player;
            DamageContext = context;
        }
    }
    
    public struct PlayerDamagedEvent : IEvent
    {
        public PlayerHealth Health { get; }
        public IDamageContext DamageContext { get; }
        
        public PlayerDamagedEvent(PlayerHealth health, IDamageContext damageContext)
        {
            Health = health;
            DamageContext = damageContext;
        }
    }
}