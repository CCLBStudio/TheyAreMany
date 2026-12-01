using System;
using System.Collections.Generic;
using CCLBStudio.DependencyInjection;
using CCLBStudio.EventBus;
using CCLBStudio.ScriptableValue;
using Game.Objective;
using Game.Player.Health;
using Sirenix.OdinInspector;
using CCLBStudio.ScriptableBehaviours;
using UnityEngine;

namespace Game.GameOver
{
    public sealed partial class GameOverManager : MonoBehaviour, IEventListener<PlayerKilledEvent>, IEventListener<ObjectiveDestroyed>
    {
        [SerializeField] private List<ScriptableAction> onGameOver;
        
        [Inject] private PlayerFacadeListValue _players;
        [NonSerialized] private int _killedPlayers;
        private bool _gameOver;

        private void Awake()
        {
            _gameOver = false;
        }

        private void OnEnable()
        {
            EventBus<PlayerKilledEvent>.Subscribe(this);
            EventBus<ObjectiveDestroyed>.Subscribe(this);
        }

        private void OnDisable()
        {
            EventBus<PlayerKilledEvent>.Unsubscribe(this);
            EventBus<ObjectiveDestroyed>.Unsubscribe(this);
        }

        public void OnEvent(in PlayerKilledEvent evt)
        {
            _killedPlayers++;
            if (_killedPlayers >= _players.Count)
            {
                TriggerGameOver();
            }
        }
        
        public void OnEvent(in ObjectiveDestroyed evt)
        {
            TriggerGameOver();
        }
        
        private void TriggerGameOver()
        {
            if (_gameOver)
            {
                return;
            }
            
            _gameOver = true;
            foreach (var action in onGameOver)
            {
                action.Execute();
            }
            
            EvtBus.Raise(new GameOverEvent());
        }

        #region Editor
        #if UNITY_EDITOR
        
        [Button("Trigger Game Over")]
        private void TriggerGameOverEditor()
        {
            if (!Application.isPlaying)
            {
                return;
            }
            
            _gameOver = false;
            TriggerGameOver();
        }
        
        #endif
        #endregion
    }
}
