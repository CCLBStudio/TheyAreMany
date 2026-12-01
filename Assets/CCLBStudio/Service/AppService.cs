using UnityEngine;

namespace CCLBStudio.Service
{
    public abstract class AppService : ScriptableObject
    {
        public virtual void Initialize()
        {
        }
        
        public virtual void OnAllServicesInitialized() { }

        public virtual void OnPostInitialize()  { }
    }
}
