using System;
using CCLBStudio.ScriptablePooling;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CCLBStudio.SmartWaves
{
    public interface IEnemyProvider
    {
        public GameObject Provide();
        public T Provide<T>() where T : Component;
    }
    
    [Serializable]
    public class InstantiateEnemyProvider : IEnemyProvider
    {
        [SerializeField] private GameObject prefab;
        
        public GameObject Provide()
        {
            if(!prefab)
            {
                Debug.LogError("Prefab is null");
                return null;
            }
            
            return Object.Instantiate(prefab);
        }

        public T Provide<T>() where T : Component
        {
            var go = Provide();
            if (!go)
            {
                return null;
            }
            
            if (!go.TryGetComponent(out T instance))
            {
                Debug.LogError($"Prefab does not contain a component of type {typeof(T).Name}");
                Object.Destroy(go);
                return null;
            }
            
            return instance;
        }
    }
    
    [Serializable]
    public class PooledEnemyProvider : IEnemyProvider
    {
        [SerializeField] private ScriptablePool pool;

        public GameObject Provide()
        {
            if(!pool)
            {
                Debug.LogError("Pool is null");
                return null;
            }
            
            return pool.RequestObjectAsGo();
        }

        public T Provide<T>() where T : Component
        {
            if(!pool)
            {
                Debug.LogError("Pool is null");
                return null;
            }

            return pool.RequestComponent<T>();
        }
    }
}