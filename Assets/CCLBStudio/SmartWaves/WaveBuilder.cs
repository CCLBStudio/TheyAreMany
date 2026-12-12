using System;
using System.Collections.Generic;
using CCLBStudio.RNG;
using UnityEngine;

namespace CCLBStudio.SmartWaves
{
    public class WaveBuilder
    {
        public int CurrentWaveIndex => _currentWaveIndex;

        private int _currentWaveIndex;
        private readonly RngService _rngService;
        private readonly EnemyLootTable _table = new(new List<WeightedEnemy>());

        public WaveBuilder(RngService rngService)
        {
            _rngService = rngService ? rngService : throw new ArgumentNullException(nameof(rngService));
        }

        public ComputedWave BuildNextWave(WaveConfig config)
        {
            if (!config)
            {
                throw new ArgumentNullException(nameof(config));
            }

            config.Validate();
            int waveIndex = checked(_currentWaveIndex + 1);
            var wave = new ComputedWave(waveIndex, config.GetBudgetForWave(waveIndex));
            var rules = config.Rules ?? Array.Empty<IWaveRule>();

            foreach (var mandatoryEnemy in config.GetMandatoryEnemiesForWave(waveIndex))
            {
                var violatedRules = new HashSet<IWaveRule>();
                for (int i = 0; i < mandatoryEnemy.Count; i++)
                {
                    foreach (var rule in rules)
                    {
                        if (!rule.IsEnemyAllowed(mandatoryEnemy.Profile, wave) && violatedRules.Add(rule))
                        {
                            wave.ReportError($"Mandatory enemy '{mandatoryEnemy.Profile.name}' overrides rule '{rule.GetType().Name}'.", config);
                        }
                    }
                    wave.AddEnemy(mandatoryEnemy.Profile);
                }
            }

            if (wave.RemainingBudget < 0)
            {
                wave.ReportError($"Mandatory enemies exceed the budget by {-wave.RemainingBudget}.", config);
            }

            while (wave.RemainingBudget > 0)
            {
                var candidates = new List<WeightedEnemy>();
                foreach (var enemy in config.Enemies ?? Array.Empty<EnemyConfig>())
                {
                    if (enemy.Profile.Cost > wave.RemainingBudget || !enemy.IsAvailableForWave(waveIndex))
                    {
                        continue;
                    }

                    bool allowed = true;
                    foreach (var rule in rules)
                    {
                        if (!rule.IsEnemyAllowed(enemy.Profile, wave))
                        {
                            allowed = false;
                            break;
                        }
                    }

                    if (allowed)
                    {
                        var weightedEnemy = new WeightedEnemy(enemy, waveIndex);
                        if (weightedEnemy.Weight > 0f)
                        {
                            candidates.Add(weightedEnemy);
                        }
                    }
                }

                if (candidates.Count == 0)
                {
                    break;
                }

                // Reuse the table: RngService keeps a picker cache keyed by table instance.
                _table.Rebuild(candidates);
                if (_rngService.RebuildAndPick(_table) is not WeightedEnemy pickedEnemy)
                {
                    throw new InvalidOperationException($"Wave {waveIndex}: loot selection returned no enemy.");
                }

                wave.AddEnemy(pickedEnemy.Profile);
            }

            _currentWaveIndex = waveIndex;
            return wave;
        }
    }

    public class ComputedWave
    {
        public ComputedWaveEnemy[] Enemies { get; private set; } = Array.Empty<ComputedWaveEnemy>();
        public int Index { get; }
        public int Budget { get; }
        public int SpentBudget { get; private set; }
        public int RemainingBudget => Budget - SpentBudget;
        public int TotalCount { get; private set; }
        public IReadOnlyList<string> Errors => _errors;

        private readonly List<string> _errors = new();
        
        internal ComputedWave(int index, int budget)
        {
            Index = index;
            Budget = budget;
        }

        public ComputedWaveEnemy GetEnemy(EnemyProfile enemy)
        {
            return Array.Find(Enemies, x => x.profile == enemy);
        }

        internal void AddEnemy(EnemyProfile enemy)
        {
            var entry = GetEnemy(enemy);
            if (entry == null)
            {
                entry = new ComputedWaveEnemy { profile = enemy };
                var entries = Enemies;
                Array.Resize(ref entries, entries.Length + 1);
                entries[^1] = entry;
                Enemies = entries;
            }

            entry.count = checked(entry.count + 1);
            SpentBudget = checked(SpentBudget + enemy.Cost);
            TotalCount++;
        }

        internal void ReportError(string message, WaveConfig config)
        {
            message = $"Wave {Index}: {message}";
            _errors.Add(message);
            Debug.LogError(message, config);
        }
    }

    [Serializable]
    public class ComputedWaveEnemy
    {
        public EnemyProfile profile;
        public int count;
    }
}
