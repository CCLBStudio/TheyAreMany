using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CCLBStudio.Loot;
using CCLBStudio.SmartWaves;
using CCLBStudio.SmartWaves.Editor;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

public static class SmartWavesValidation
{
    private static readonly List<Object> Created = new();

    public static void Run()
    {
        var tests = new Action[]
        {
            FullSequenceAndBudget,
            MandatoryOnlyAndAggregation,
            RulesAndMandatoryOverrides,
            AvailabilityAndWeights,
            InvalidConfigurationAndIndex,
            TableIdentityAndRawWeights,
            WeightedDistribution,
            SimulatorDeterminismAndIsolation,
            SimulatorReportsMandatoryConflicts
        };
        try
        {
            foreach (var test in tests)
            {
                test();
                Debug.Log("PASS: " + test.Method.Name);
                Cleanup();
            }
            Debug.Log($"SMART_WAVES_VALIDATION_PASSED: {tests.Length} tests");
            EditorApplication.Exit(0);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            Cleanup();
            EditorApplication.Exit(1);
        }
    }

    private static void FullSequenceAndBudget()
    {
        var enemy = Enemy("Basic", 3);
        var config = Config(10, 3, Entry(enemy));
        var builder = new WaveBuilder(Service());
        for (int i = 1; i <= 3; i++)
        {
            var wave = builder.BuildNextWave(config);
            Assert(wave.Index == i && wave.TotalCount == 3, "Wave numbering and generated output.");
            Assert(wave.SpentBudget == 9 && wave.RemainingBudget == 1, "Exact costs and remainder.");
            Assert(wave.GetEnemy(enemy).count == 3, "Enemy lookup.");
        }
        Expect<ArgumentOutOfRangeException>(() => builder.BuildNextWave(config));
        Assert(builder.CurrentWaveIndex == 3, "No index advance after exhaustion.");
        Set(config, "budget", AnimationCurve.Linear(0f, 0f, 1f, 100f));
        Assert(config.GetBudgetForWave(1) == 33 && config.GetBudgetForWave(3) == 100, "Existing normalized budget semantics.");
        var single = Config(2, 1, Entry(Enemy("Single", 1)));
        Assert(new WaveBuilder(Service()).BuildNextWave(single).TotalCount == 2, "Single-wave config.");
    }

    private static void MandatoryOnlyAndAggregation()
    {
        var enemy = Enemy("Boss", 5);
        var config = Config(10, 1);
        Set(config, "mandatoryEnemies", new[] { Mandatory(enemy, 1), Mandatory(enemy, 1) });
        var exact = new WaveBuilder(Service()).BuildNextWave(config);
        Assert(exact.Enemies.Length == 1 && exact.TotalCount == 2 && exact.RemainingBudget == 0, "Mandatory-only exact budget.");

        Set(config, "budget", AnimationCurve.Constant(0, 1, 4));
        var excess = new WaveBuilder(Service()).BuildNextWave(config);
        Assert(excess.TotalCount == 2 && excess.RemainingBudget == -6 && excess.Errors.Count == 1, "Mandatory budget overrides are reported.");

        Set(config, "budget", AnimationCurve.Constant(0, 1, 20));
        var remainder = new WaveBuilder(Service()).BuildNextWave(config);
        Assert(remainder.TotalCount == 2 && remainder.RemainingBudget == 10, "Mandatory results survive no random candidates.");
    }

    private static void RulesAndMandatoryOverrides()
    {
        var limited = Enemy("Limited", 1);
        var other = Enemy("Other", 1);
        var rule = new LimitedEnemy { limitedEnemy = limited, maxCount = 2 };
        var config = Config(10, 1, Entry(limited), Entry(other));
        Set(config, "rules", new IWaveRule[] { rule });
        var wave = new WaveBuilder(Service()).BuildNextWave(config);
        Assert((wave.GetEnemy(limited)?.count ?? 0) <= 2 && wave.TotalCount == 10, "Cap must not exclude unrelated enemies.");
        Assert(rule.IsEnemyAllowed(other, wave), "LimitedEnemy only applies to its target.");

        rule.maxCount = 0;
        wave = new WaveBuilder(Service()).BuildNextWave(config);
        Assert(wave.GetEnemy(limited) == null && wave.GetEnemy(other).count == 10, "Zero maximum excludes target.");

        Set(config, "mandatoryEnemies", new[] { Mandatory(limited, 3) });
        wave = new WaveBuilder(Service()).BuildNextWave(config);
        Assert(wave.GetEnemy(limited).count == 3 && wave.GetEnemy(other).count == 7, "Mandatory enemies override cap; random ones still obey.");
        Assert(wave.Errors.Count == 1, "One error per violated mandatory rule, not one per instance.");

        Set(config, "rules", new IWaveRule[] { new TotalLimitRule { maximum = 4 } });
        wave = new WaveBuilder(Service()).BuildNextWave(config);
        Assert(wave.TotalCount == 4, "Custom rules see the live partial wave.");
    }

    private static void AvailabilityAndWeights()
    {
        var enemy = Enemy("Available", 1);
        var entry = Entry(enemy);
        Set(entry, "firstWave", 2);
        Set(entry, "lastWave", 2);
        var config = Config(3, 3, entry);
        var builder = new WaveBuilder(Service());
        Assert(builder.BuildNextWave(config).TotalCount == 0, "Not available before first wave.");
        Assert(builder.BuildNextWave(config).TotalCount == 3, "Inclusive availability range.");
        Assert(builder.BuildNextWave(config).TotalCount == 0, "Not available after last wave.");

        Set(entry, "weight", AnimationCurve.Constant(0, 1, -1));
        builder = new WaveBuilder(Service());
        builder.BuildNextWave(config);
        Assert(builder.BuildNextWave(config).TotalCount == 0, "Non-positive weight excludes candidate.");

        Set(entry, "firstWave", 1);
        Set(entry, "lastWave", 3);
        var curve = AnimationCurve.Linear(10, 0, 20, 2);
        Set(entry, "weight", curve);
        Assert(entry.GetWeightForWave(1) == 0 && Mathf.Approximately(entry.GetWeightForWave(2), 1) &&
               entry.GetWeightForWave(3) == 2, "Weights normalized across finite availability range.");
        Assert(ReferenceEquals(Get(entry, "weight"), curve) && curve[0].time == 10, "Reading weights must not mutate config.");
    }

    private static void InvalidConfigurationAndIndex()
    {
        var enemy = Enemy("Invalid", 0);
        var config = Config(10, 1, Entry(enemy));
        var builder = new WaveBuilder(Service());
        Expect<InvalidOperationException>(() => builder.BuildNextWave(config));
        Assert(builder.CurrentWaveIndex == 0, "Invalid config does not consume a wave.");
        Set(enemy, "cost", 1);
        Set(config, "mandatoryEnemies", null);
        Set(config, "rules", null);
        Assert(builder.BuildNextWave(config).TotalCount == 10, "Null optional arrays are treated as empty.");

        Set(config, "enemies", new EnemyConfig[] { null });
        Expect<InvalidOperationException>(config.Validate);
        Set(config, "enemies", new[] { Entry(enemy) });
        Set(config, "rules", new IWaveRule[] { null });
        Expect<InvalidOperationException>(config.Validate);
        Set(config, "rules", Array.Empty<IWaveRule>());
        Set(config, "budget", AnimationCurve.Constant(0, 1, -1));
        Expect<InvalidOperationException>(() => new WaveBuilder(Service()).BuildNextWave(config));
        Set(config, "budget", AnimationCurve.Constant(0, 1, 10));
        Set(config.Enemies[0], "weight", AnimationCurve.Constant(0, 1, float.PositiveInfinity));
        Expect<InvalidOperationException>(() => new WaveBuilder(Service()).BuildNextWave(config));
    }

    private static void TableIdentityAndRawWeights()
    {
        var first = Enemy("SharedIdFirst", 1);
        var second = Enemy("SharedIdSecond", 1);
        Set(second, "enemyId", new EnemyId("SharedIdFirst"));
        var config = Config(100, 2, Entry(first), Entry(second));
        Set(config.Enemies[0], "weight", AnimationCurve.Constant(0, 1, 3f));
        Set(config.Enemies[1], "weight", AnimationCurve.Constant(0, 1, 1f));
        var table = new EnemyLootTable(new List<WeightedEnemy>
        {
            new WeightedEnemy(config.Enemies[0], 1),
            new WeightedEnemy(config.Enemies[1], 1)
        });
        Assert(table.Entries[0].weight == 3f && table.Entries[1].weight == 1f,
            "The table must preserve raw relative weights.");
        var service = Service();
        var builder = new WaveBuilder(service);
        var wave = builder.BuildNextWave(config);
        Assert(wave.Enemies.Length == 2 && wave.TotalCount == 100, "Selection preserves profile identity even with shared IDs.");
        builder.BuildNextWave(config);
        var cache = (System.Collections.IDictionary)Get(service, "_pickers");
        Assert(cache.Count == 1, "Only one table is retained by the picker cache across draws and waves.");
    }

    private static void WeightedDistribution()
    {
        var first = Enemy("Heavy", 1);
        var second = Enemy("Light", 1);
        var heavy = Entry(first);
        Set(heavy, "weight", AnimationCurve.Constant(0, 1, 3));
        var config = Config(10000, 1, heavy, Entry(second));
        foreach (var picker in new[] { PickerType.PrefixSum, PickerType.AliasSum })
        {
            var wave = WaveSimulatorWindow.RunSimulation(config, 42, picker, false)[0];
            double fraction = wave.GetEnemy(first).count / 10000d;
            Assert(Math.Abs(fraction - 0.75d) < 0.025d, $"3:1 distribution with {picker}: {fraction}.");
        }
    }

    private static void SimulatorDeterminismAndIsolation()
    {
        var config = Config(20, 3, Entry(Enemy("A", 2)), Entry(Enemy("B", 3)));
        var before = EditorJsonUtility.ToJson(config);
        var state = UnityEngine.Random.state;
        try
        {
            foreach (var picker in new[] { PickerType.PrefixSum, PickerType.AliasSum })
            {
                var a = WaveSimulatorWindow.RunSimulation(config, 17, picker, false);
                var b = WaveSimulatorWindow.RunSimulation(config, 17, picker, false);
                Assert(a.Count == 3 && Signature(a) == Signature(b), $"Reproducible editor simulation with {picker}.");
            }

            float actualNext = UnityEngine.Random.value;
            UnityEngine.Random.state = state;
            Assert(actualNext == UnityEngine.Random.value, "Simulation must not consume global Unity random state.");
            Assert(EditorJsonUtility.ToJson(config) == before, "Simulation leaves the source asset unchanged.");
            Assert(Resources.FindObjectsOfTypeAll<LootService>().All(s => (s.hideFlags & HideFlags.HideAndDontSave) == 0),
                "Temporary simulator services are destroyed.");
        }
        finally
        {
            UnityEngine.Random.state = state;
        }
    }

    private static void SimulatorReportsMandatoryConflicts()
    {
        var enemy = Enemy("Boss", 5);
        var config = Config(4, 1, Entry(enemy));
        Set(config, "mandatoryEnemies", new[] { Mandatory(enemy, 2) });
        Set(config, "rules", new IWaveRule[] { new LimitedEnemy { limitedEnemy = enemy, maxCount = 1 } });
        var before = EditorJsonUtility.ToJson(config);
        var loggedErrors = new List<string>();
        Application.LogCallback capture = (condition, stack, type) =>
        {
            if (type == LogType.Error)
            {
                loggedErrors.Add(condition);
            }
        };
        Application.logMessageReceived += capture;
        try
        {
            var wave = WaveSimulatorWindow.RunSimulation(config, 123, PickerType.PrefixSum, false)[0];
            Assert(wave.TotalCount == 2 && wave.RemainingBudget == -6, "Simulation preserves mandatory overrides.");
            Assert(wave.Errors.Count == 2 && loggedErrors.Count == 2, "Both rule and budget conflicts are shown and logged.");
            Assert(wave.Errors.Any(e => e.Contains("LimitedEnemy")) && wave.Errors.Any(e => e.Contains("budget")),
                "Each simulated conflict identifies its cause.");
            Assert(EditorJsonUtility.ToJson(config) == before, "Simulation leaves serialized rules and obligations intact.");
        }
        finally
        {
            Application.logMessageReceived -= capture;
        }
    }

    private static string Signature(List<ComputedWave> waves)
    {
        return string.Join(";", waves.Select(w => string.Join(",", w.Enemies.Select(e => $"{e.enemy.name}:{e.count}"))));
    }

    private static EnemyProfile Enemy(string name, int cost)
    {
        var enemy = Create<EnemyProfile>();
        enemy.name = name;
        Set(enemy, "cost", cost);
        Set(enemy, "enemyId", new EnemyId(name));
        return enemy;
    }

    private static EnemyConfig Entry(EnemyProfile profile)
    {
        var entry = new EnemyConfig();
        Set(entry, "profile", profile);
        return entry;
    }

    private static MandatoryEnemyConfig Mandatory(EnemyProfile profile, int count)
    {
        var entry = new MandatoryEnemyConfig();
        Set(entry, "profile", profile);
        Set(entry, "count", count);
        return entry;
    }

    private static WaveConfig Config(int budget, int waves, params EnemyConfig[] enemies)
    {
        var config = Create<WaveConfig>();
        Set(config, "budget", AnimationCurve.Constant(0, 1, budget));
        Set(config, "waveCount", waves);
        Set(config, "enemies", enemies);
        return config;
    }

    private static LootService Service()
    {
        var service = Create<LootService>();
        Set(service, "randomSeed", false);
        Set(service, "seed", 42);
        service.Initialize();
        return service;
    }

    private static T Create<T>() where T : ScriptableObject
    {
        var instance = ScriptableObject.CreateInstance<T>();
        Created.Add(instance);
        return instance;
    }

    private static FieldInfo Field(object target, string name)
    {
        for (var type = target.GetType(); type != null; type = type.BaseType)
        {
            var field = type.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (field != null)
            {
                return field;
            }
        }
        throw new MissingFieldException(target.GetType().Name, name);
    }

    private static void Set(object target, string field, object value) => Field(target, field).SetValue(target, value);
    private static object Get(object target, string field) => Field(target, field).GetValue(target);

    private static void Expect<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return; }
        throw new Exception($"Expected {typeof(T).Name}.");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new Exception(message);
        }
    }

    private static void Cleanup()
    {
        foreach (var instance in Created)
        {
            if (instance) Object.DestroyImmediate(instance);
        }
        Created.Clear();
    }

    [Serializable]
    private class TotalLimitRule : IWaveRule
    {
        public int maximum;
        public bool IsEnemyAllowed(EnemyProfile enemy, ComputedWave wave) => wave.TotalCount < maximum;
    }
}
