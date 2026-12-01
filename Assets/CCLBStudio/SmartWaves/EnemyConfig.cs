using System;
using CCLBStudio.Extensions;
using UnityEngine;

namespace CCLBStudio.SmartWaves
{
    [Serializable]
    public class EnemyConfig
    {
        public EnemyProfile Profile => profile;
        
        [SerializeField] private EnemyProfile profile;
        [Min(1)][SerializeField] private int firstWave = 1;
        [Min(0)][SerializeField] private int lastWave;
        [SerializeField] private AnimationCurve weight = AnimationCurve.Linear(0, 1, 1, 1);
        
        public bool IsAvailableForWave(int waveIndex)
        {
            return waveIndex >= firstWave && (lastWave <= 0 || waveIndex <= lastWave);
        }
        
        public float GetWeightForWave(int waveIndex)
        {
            if(!IsAvailableForWave(waveIndex))
            {
                return 0f;
            }

            var normalizedWeight = weight.IsNormalizedOnX() ? weight : weight.RemapX01();
            
            float t = lastWave > 0
                ? Mathf.InverseLerp(firstWave, lastWave, waveIndex)
                : 0f;

            float value = normalizedWeight.Evaluate(t);
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                throw new InvalidOperationException($"Enemy '{profile.name}' has a non-finite weight at wave {waveIndex}.");
            }

            return Mathf.Max(0f, value);
        }

        internal void Validate()
        {
            if (!profile || profile.Cost <= 0 || profile.EnemyId == null || profile.EnemyId.IsEmpty)
            {
                throw new InvalidOperationException("Each enemy must have a profile, a positive cost and a non-empty EnemyId.");
            }

            if (firstWave < 1 || lastWave < 0 || (lastWave > 0 && lastWave < firstWave))
            {
                throw new InvalidOperationException($"Enemy '{profile.name}' has an invalid wave range.");
            }

            if (weight == null || weight.length == 0)
            {
                throw new InvalidOperationException($"Enemy '{profile.name}' has no weight curve.");
            }
        }
    }
    
    [Serializable]
    public class MandatoryEnemyConfig : EnemyConfig
    {
        [Min(1)][SerializeField] private int count = 1;
        
        public int Count => count;
    }
}