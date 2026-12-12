using System;
using CCLBStudio.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;

namespace CCLBStudio.SmartWaves
{
    [CreateAssetMenu(fileName = "NewWaveConfig", menuName = "CCLB Studio/SmartWaves/Wave Config")]
    public class WaveConfig : ScriptableObject
    {
        public int WaveCount => waveCount;
        public EnemyConfig[] Enemies => enemies;
        public IWaveRule[] Rules => rules;
        
        [SerializeField] private AnimationCurve budget = AnimationCurve.Linear(0f, 10f, 1f, 100f);
        [Min(1)][SerializeField] private int waveCount = 10;
        [SerializeField] private EnemyConfig[] enemies = Array.Empty<EnemyConfig>();
        [SerializeField] private MandatoryEnemyConfig[] mandatoryEnemies = Array.Empty<MandatoryEnemyConfig>();
        [SerializeReference] private IWaveRule[] rules = Array.Empty<IWaveRule>();
        
        [Header("Spawning Settings")]
        [SerializeField] private AnimationCurve spawnRate = AnimationCurve.Linear(0f, 1f, 1f, 1f);
        [SerializeField] private bool randomizeSpawnRate = true;
        [SerializeField][MinMaxSlider(0.5f, 2f, true)] private Vector2 spawnRateRandomizationFactor;
        [SerializeField] private float maxTimeBetweenWaves = 10f;
        
        
        public void Validate()
        {
            if (waveCount < 1 || budget == null || budget.length == 0)
            {
                throw new InvalidOperationException("WaveCount must be positive and a budget curve is required.");
            }

            foreach (var enemy in enemies ?? Array.Empty<EnemyConfig>())
            {
                if (enemy == null)
                {
                    throw new InvalidOperationException("The enemy list contains a null entry.");
                }
                enemy.Validate();
            }

            foreach (var enemy in mandatoryEnemies ?? Array.Empty<MandatoryEnemyConfig>())
            {
                if (enemy == null || enemy.Count < 1)
                {
                    throw new InvalidOperationException("Mandatory enemies require an entry and a positive count.");
                }
                enemy.Validate();
            }

            foreach (var rule in rules ?? Array.Empty<IWaveRule>())
            {
                if (rule == null)
                {
                    throw new InvalidOperationException("The rule list contains a null entry.");
                }
            }
        }
        
        public int GetBudgetForWave(int waveIndex)
        {
            if(waveIndex < 1 || waveIndex > waveCount)
            {
                throw new ArgumentOutOfRangeException(nameof(waveIndex), $"Wave index must be between 1 and {waveCount}");
            }
            
            float value = budget.Evaluate((float)waveIndex / waveCount);
            if (float.IsNaN(value) || float.IsInfinity(value) || value < 0f || (double)value > int.MaxValue)
            {
                throw new InvalidOperationException($"Wave {waveIndex} has an invalid budget: {value}.");
            }

            return Mathf.RoundToInt(value);
        }
        
        public MandatoryEnemyConfig[] GetMandatoryEnemiesForWave(int waveIndex)
        {
            if(waveIndex < 1 || waveIndex > waveCount)
            {
                throw new ArgumentOutOfRangeException(nameof(waveIndex), $"Wave index must be between 1 and {waveCount}");
            }
            
            return Array.FindAll(mandatoryEnemies ?? Array.Empty<MandatoryEnemyConfig>(), e => e.IsAvailableForWave(waveIndex));
        }
        
        public float GetSpawnRateForWave(int waveIndex)
        {
            if(waveIndex < 1 || waveIndex > waveCount)
            {
                throw new ArgumentOutOfRangeException(nameof(waveIndex), $"Wave index must be between 1 and {waveCount}");
            }
            
            var curve = spawnRate.IsNormalizedOnX() ? spawnRate : spawnRate.RemapX01();
            float value = curve.Evaluate((float)waveIndex / waveCount);
            if (float.IsNaN(value) || float.IsInfinity(value) || value < 0f)
            {
                throw new InvalidOperationException($"Wave {waveIndex} has an invalid spawn rate: {value}.");
            }

            if(randomizeSpawnRate)
            {
                float randomFactor = UnityEngine.Random.Range(spawnRateRandomizationFactor.x, spawnRateRandomizationFactor.y);
                value *= randomFactor;
            }

            return value;
        }
        
        public float GetTimeBetweenWaves()
        {
            return maxTimeBetweenWaves;
        }
        
        #if UNITY_EDITOR

        private void OnValidate()
        {
            if(budget != null && budget.length > 0 && !budget.IsNormalizedOnX())
            {
                budget = budget.RemapX01();
            }
        }

#endif
    }
}