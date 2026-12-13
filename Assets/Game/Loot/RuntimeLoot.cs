using System;
using CCLBStudio.Extensions;
using CCLBStudio.ScriptablePooling;
using UnityEngine;

namespace Game.Loot
{
    public abstract class RuntimeLoot<TRootComponent> : MonoBehaviour, IScriptablePooledObject
    {
        public virtual ScriptablePool Pool { get; set; }

        [SerializeField] private Canvas canvas;
        [SerializeField] private bool destroyOnConsume = true;

        #region Unity Events

        private void OnTriggerEnter2D(Collider2D other)
        {            
            if(!other.TryGetComponentOnRoot(out TRootComponent comp))
            {
                return;
            }

            if(!CanConsume(comp))
            {
                return;
            }

            if (canvas)
            {
                ShowUI();
                return;
            }
            
            Consume(comp);
            
            if(destroyOnConsume)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (canvas)
            {
                HideUI();
            }
        }

        #endregion

        #region UI

        protected virtual void ShowUI() => canvas.enabled = true;

        protected virtual void HideUI() => canvas.enabled = false;

        #endregion

        #region Consuming

        protected abstract void Consume(TRootComponent component);
        
        protected virtual bool CanConsume(TRootComponent component) => true;

        #endregion


        #region Pooled Object

        public virtual void OnObjectCreated()
        {
        }

        public virtual void OnObjectRequested()
        {
        }

        public virtual void OnObjectReleased()
        {
        }

        #endregion
    }
}