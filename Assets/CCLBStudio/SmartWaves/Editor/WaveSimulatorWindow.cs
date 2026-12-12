using System;
using System.Collections.Generic;
using CCLBStudio.RNG;
using UnityEditor;
using UnityEngine;

namespace CCLBStudio.SmartWaves.Editor
{
    public class WaveSimulatorWindow : EditorWindow
    {
        [SerializeField] private WaveConfig config;
        [SerializeField] private int seed = 12345;
        [SerializeField] private PickerType picker = PickerType.PrefixSum;

        private readonly List<ComputedWave> _waves = new();
        private readonly HashSet<int> _expanded = new();
        private Vector2 _scroll;
        private string _error;
        private string _resultLabel;

        [MenuItem("Tools/CCLB Studio/SmartWaves/Wave Simulator")]
        private static void Open()
        {
            var window = GetWindow<WaveSimulatorWindow>("Wave Simulator");
            if (Selection.activeObject is WaveConfig selected)
            {
                window.SetConfig(selected);
            }
        }

        [MenuItem("Assets/CCLB Studio/SmartWaves/Simulate Waves", true)]
        private static bool CanOpenSelected()
        {
            return Selection.activeObject is WaveConfig;
        }

        [MenuItem("Assets/CCLB Studio/SmartWaves/Simulate Waves")]
        private static void OpenSelected()
        {
            Open();
        }

        private void OnSelectionChange()
        {
            if (Selection.activeObject is WaveConfig selected && selected != config)
            {
                SetConfig(selected);
                Repaint();
            }
        }

        private void SetConfig(WaveConfig value)
        {
            config = value;
            ClearResults();
        }

        private void ClearResults()
        {
            _waves.Clear();
            _expanded.Clear();
            _error = null;
            _resultLabel = null;
        }

        private void OnGUI()
        {
            EditorGUI.BeginChangeCheck();
            var selected = (WaveConfig)EditorGUILayout.ObjectField("Wave Config", config, typeof(WaveConfig), false);
            if (EditorGUI.EndChangeCheck())
            {
                SetConfig(selected);
            }

            EditorGUI.BeginChangeCheck();
            seed = EditorGUILayout.IntField("Seed", seed);
            picker = (PickerType)EditorGUILayout.EnumPopup("Picker", picker);
            if (EditorGUI.EndChangeCheck())
            {
                ClearResults();
            }

            EditorGUILayout.HelpBox(
                "Generates every wave using WaveBuilder, without spawning enemies or modifying the RngService asset. " +
                "The same config, seed and picker reproduce the same results. Re-run after editing the config.",
                MessageType.Info);

            using (new EditorGUI.DisabledScope(!config))
            {
                if (GUILayout.Button("Simulate All Waves"))
                {
                    Simulate();
                }
            }

            if (!string.IsNullOrEmpty(_error))
            {
                EditorGUILayout.HelpBox(_error, MessageType.Error);
            }

            if (_waves.Count == 0)
            {
                return;
            }

            EditorGUILayout.LabelField(_resultLabel, EditorStyles.boldLabel);
            DrawChart();
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            foreach (var wave in _waves)
            {
                bool expanded = EditorGUILayout.Foldout(_expanded.Contains(wave.Index),
                    $"Wave {wave.Index} | Enemies: {wave.TotalCount} | Budget: {wave.Budget} | " +
                    $"Spent: {wave.SpentBudget} | Remaining: {wave.RemainingBudget}", true);
                if (expanded)
                {
                    _expanded.Add(wave.Index);
                    DrawWave(wave);
                }
                else
                {
                    _expanded.Remove(wave.Index);
                }
            }
            EditorGUILayout.EndScrollView();
        }

        private void Simulate()
        {
            ClearResults();
            try
            {
                config.Validate();
                var results = RunSimulation(config, seed, picker);
                if (results == null)
                {
                    _error = "Simulation cancelled. No partial results were retained.";
                    return;
                }

                _waves.AddRange(results);
                _resultLabel = $"{config.name} | Seed: {seed} | Picker: {picker} | Waves: {_waves.Count}";
                _expanded.Add(1);
            }
            catch (Exception exception)
            {
                _error = exception.Message;
                Debug.LogException(exception, config);
            }
        }

        internal static List<ComputedWave> RunSimulation(WaveConfig source, int simulationSeed, PickerType pickerType,
            bool showProgress = true)
        {
            RngService service = null;
            WaveConfig simulationConfig = null;
            try
            {
                simulationConfig = Instantiate(source);
                simulationConfig.hideFlags = HideFlags.HideAndDontSave;
                service = CreateInstance<RngService>();
                service.hideFlags = HideFlags.HideAndDontSave;
                // Seed the isolated service without consuming UnityEngine.Random.
                var settings = new SerializedObject(service);
                settings.FindProperty("randomSeed").boolValue = false;
                settings.FindProperty("seed").intValue = simulationSeed;
                settings.ApplyModifiedPropertiesWithoutUndo();
                service.Initialize();
                service.CurrentPickerType = pickerType;

                var builder = new WaveBuilder(service);
                var results = new List<ComputedWave>();
                for (int i = 0; i < simulationConfig.WaveCount; i++)
                {
                    if (showProgress && EditorUtility.DisplayCancelableProgressBar("Wave Simulator",
                            $"Generating wave {i + 1} / {simulationConfig.WaveCount}",
                            (float)i / simulationConfig.WaveCount))
                    {
                        return null;
                    }
                    results.Add(builder.BuildNextWave(simulationConfig));
                }
                return results;
            }
            finally
            {
                if (showProgress)
                {
                    EditorUtility.ClearProgressBar();
                }
                if (service)
                {
                    DestroyImmediate(service);
                }
                if (simulationConfig)
                {
                    DestroyImmediate(simulationConfig);
                }
            }
        }

        private static void DrawWave(ComputedWave wave)
        {
            using (new EditorGUI.IndentLevelScope())
            {
                foreach (var error in wave.Errors)
                {
                    EditorGUILayout.HelpBox(error, MessageType.Error);
                }
                if (wave.TotalCount == 0)
                {
                    EditorGUILayout.HelpBox("Empty wave: no mandatory enemy or affordable, allowed candidate with a positive weight.",
                        MessageType.Warning);
                }
                foreach (var entry in wave.Enemies)
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        EditorGUILayout.ObjectField(entry.profile, typeof(EnemyProfile), false);
                        EditorGUILayout.LabelField($"x{entry.count} | Cost: {(long)entry.count * entry.profile.Cost}",
                            GUILayout.Width(180));
                    }
                }
            }
        }

        private void DrawChart()
        {
            var rect = GUILayoutUtility.GetRect(100f, 160f, GUILayout.ExpandWidth(true));
            if (Event.current.type != EventType.Repaint)
            {
                return;
            }

            EditorGUI.DrawRect(rect, new Color(0.12f, 0.12f, 0.12f));
            var plot = new Rect(rect.x + 8f, rect.y + 8f, rect.width - 16f, rect.height - 32f);
            double maximum = 1d;
            foreach (var wave in _waves)
            {
                maximum = Math.Max(maximum, Math.Max(wave.Budget, wave.SpentBudget));
            }

            Handles.BeginGUI();
            var oldColor = Handles.color;
            try
            {
                float width = plot.width / _waves.Count;
                for (int i = 0; i < _waves.Count; i++)
                {
                    var wave = _waves[i];
                    float x = plot.x + (i + 0.5f) * width;
                    float height = (float)(wave.SpentBudget / maximum) * plot.height;
                    EditorGUI.DrawRect(new Rect(plot.x + i * width, plot.yMax - height,
                            Mathf.Max(1f, width - 2f), height),
                        wave.RemainingBudget < 0 ? new Color(0.85f, 0.3f, 0.25f) : new Color(0.25f, 0.65f, 0.85f));
                    float budgetY = plot.yMax - (float)(wave.Budget / maximum) * plot.height;
                    Handles.color = Color.yellow;
                    Handles.DrawLine(new Vector3(x - width * 0.4f, budgetY), new Vector3(x + width * 0.4f, budgetY));
                }
            }
            finally
            {
                Handles.color = oldColor;
                Handles.EndGUI();
            }
            GUI.Label(new Rect(rect.x + 8f, rect.yMax - 22f, rect.width - 16f, 20f),
                $"Waves 1 - {_waves.Count} | Blue: spent / Red: over budget / Yellow: budget | Max: {maximum:0}");
        }
    }
}
