using System;
using CCLBStudio.DependencyInjection;
using CCLBStudio.EventBus;
using CCLBStudio.WWW;
using Game.Enemies;
using Game.GameOver;
using Game.ModularWeapon;
using Game.Player.Health;
using Game.WWW;
using UnityEngine;

namespace Game.GlobalGameStats
{
    public partial class GameStatsManager : InjectedMonoBehaviour, IEventListener<PlayerDamagedEvent>, IEventListener<BulletShotEvent>, IEventListener<GameOverEvent>, IEventListener<EnemyDamagedEvent>, IEventListener<EnemyKilledEvent>
    {
        [Inject] private GameWebService _gameWebService;
        private readonly GlobalGameStatsDto _sessionDto = new();
        
        private async void TrySendEndGameStats()
        {
            try
            {
                var response = await _gameWebService
                    .PostEndGameStats(_sessionDto)
                    .ThrowIfError()
                    .ParsedData();
                
                Debug.Log($"Successfully sent end game stats with response: {response}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Exception while sending end game stats: {ex.Message}");
            }
        }

        #region Events

        public void OnEvent(in GameOverEvent evt)
        {
            TrySendEndGameStats();
        }
        
        public void OnEvent(in EnemyDamagedEvent evt)
        {
            _sessionDto.damageDealt += evt.DamageContext.Damage.FinalDamage;
        }

        public void OnEvent(in EnemyKilledEvent evt)
        {
            _sessionDto.enemyKilled += 1;
        }

        public void OnEvent(in BulletShotEvent evt)
        {
            _sessionDto.bulletsShot += 1;
        }

        #endregion

        public void OnEvent(in PlayerDamagedEvent evt)
        {
            _sessionDto.damageTaken += evt.DamageContext.Damage.FinalDamage;
        }
    }
}