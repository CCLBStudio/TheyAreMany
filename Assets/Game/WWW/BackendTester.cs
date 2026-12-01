using CCLBStudio.DependencyInjection;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.WWW
{
    public partial class BackendTester : MonoBehaviour
    {
        [Inject] private GameWebService _webService;
        
        [Button("Get Player")]
        private async Awaitable TestGetPlayer()
        {
            if(!Application.isPlaying)
            {
                Debug.LogError("Application is not playing. Please run the game to test the backend.");
                Debug.LogError("Application is not playing. Please run the game to test the backend.");
                return;
            }
            
            string playerName = "Sylvanas";
            var response = await _webService.GetPlayer(playerName);

            if (!response.IsSuccess)
            {
                Debug.LogError($"Failed to get player: {response.ErrorMessage}");
                return;
            }
            
            var receivedPlayer = response.Data;
            Debug.Log($"Player: {receivedPlayer.username}, Level: {receivedPlayer.level}, XP: {receivedPlayer.xp}");
        }

        [Button("Post Player")]
        private async Awaitable TestPostPlayer()
        {
            if(!Application.isPlaying)
            {
                Debug.LogError("Application is not playing. Please run the game to test the backend.");
                return;
            }
            
            var player = new PlayerDto
            {
                username = "Arthas",
                level = 10,
                xp = 1500
            };
            
            var response = await _webService.PostPlayer(player);

            if (!response.IsSuccess)
            {
                Debug.LogError($"Failed to post player: {response.ErrorMessage}");
                return;
            }
            
            var receivedPlayer = response.Data;
            Debug.Log($"Posted Player: {receivedPlayer.username}, Level: {receivedPlayer.level}, XP: {receivedPlayer.xp}");
        }
    }
}