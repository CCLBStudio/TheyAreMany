using CCLBStudio.DependencyInjection;
using CCLBStudio.Service;
using CCLBStudio.WWW;
using UnityEngine;

namespace Game.WWW
{
    [CreateAssetMenu(fileName = "GameWebService", menuName = "They Are Many/Web/Service")]
    [Provide]
    public partial class GameWebService : AppService
    {
        [SerializeField] private string baseUrl = "http://127.0.0.1:8080/api";
        private string StatsUrl => baseUrl + "/stats";
        
        public async Awaitable<Response<PlayerDto>> GetPlayer(string playerName)
        {
            string url = $"{baseUrl}/player/{playerName}";
            var r = await Web.Get<PlayerDto>(url);
            return r;
        }
        
        public async Awaitable<Response<PlayerDto>> PostPlayer(PlayerDto player)
        {
            string url = $"{baseUrl}/player";
            var r = await Web.Post<PlayerDto>(url, player);
            return r;
        }
        
        public async Awaitable<Response<GlobalGameStatsDto>> PostEndGameStats(GlobalGameStatsDto stats)
        {
            string url = $"{StatsUrl}/endgame";
            var r = await Web.Post<GlobalGameStatsDto>(url, stats);
            return r;
        }
    }
}