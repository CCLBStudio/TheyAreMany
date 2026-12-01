using System;
using UnityEngine;

namespace CCLBStudio.SmartWaves
{
    public interface IEnemyInfos
    {
        
    }
    
    [Serializable]
    public class DefaultEnemyInfos : IEnemyInfos
    {
        public string name;
        public Sprite icon;
    }
}