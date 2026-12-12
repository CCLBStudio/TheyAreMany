using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace CCLBStudio.RNG.Editor
{
    public class RngDistributionTester : EditorWindow
    {
        [SerializeField] private RngService rngService;
        [SerializeField] private RngTable rngTable;
        [SerializeField] private int pickCount = 10000;
        [SerializeField] private PickerType pickerType = PickerType.PrefixSum;

        private string _result = string.Empty;
        private Vector2 _scroll;
        private GUIStyle _resultStyle;

        [MenuItem("Tools/CCLB Studio/RNG Distribution Tester")]
        private static void Open()
        {
            GetWindow<RngDistributionTester>("RNG Tester");
        }

        private void OnEnable()
        {
            if (rngService)
            {
                return;
            }

            var guid = AssetDatabase.FindAssets("t:" + nameof(RngService)).FirstOrDefault();
            if (guid != null)
            {
                rngService = AssetDatabase.LoadAssetAtPath<RngService>(AssetDatabase.GUIDToAssetPath(guid));
            }
        }

        private void OnGUI()
        {
            _resultStyle ??= new GUIStyle(EditorStyles.textArea)
            {
                font = Font.CreateDynamicFontFromOSFont("Consolas", 12),
                wordWrap = false
            };

            rngService = (RngService)EditorGUILayout.ObjectField("RNG Service", rngService, typeof(RngService), false);
            rngTable = (RngTable)EditorGUILayout.ObjectField("RNG Table", rngTable, typeof(RngTable), false);
            pickCount = Mathf.Max(1, EditorGUILayout.IntField("Pick Count", pickCount));
            pickerType = (PickerType)EditorGUILayout.EnumPopup("Picker", pickerType);

            using (new EditorGUI.DisabledScope(!rngService || !rngTable))
            {
                if (GUILayout.Button("Run Test"))
                {
                    _result = RunTest(rngService, rngTable, pickCount, pickerType);
                    Debug.Log(_result);
                }
            }

            EditorGUILayout.Space();
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            EditorGUILayout.TextArea(_result, _resultStyle, GUILayout.ExpandHeight(true));
            EditorGUILayout.EndScrollView();
        }

        public static string RunTest(RngService serviceTemplate, RngTable table, int picks, PickerType picker = PickerType.PrefixSum)
        {
            if (!serviceTemplate || !table)
            {
                return "RngService or RngTable is missing.";
            }

            if (picks <= 0)
            {
                return "Pick count must be greater than 0.";
            }

            // Work on a clone so the asset (seed, picker cache) is never modified.
            var service = Instantiate(serviceTemplate);
            service.hideFlags = HideFlags.HideAndDontSave;

            try
            {
                service.Initialize();
                service.CurrentPickerType = picker;

                var counts = new Dictionary<string, int>();
                for (int i = 0; i < picks; i++)
                {
                    var item = service.Pick(table);
                    var id = item != null ? item.GetId() : "<null>";
                    counts[id] = counts.GetValueOrDefault(id) + 1;
                }

                var expectedWeights = new Dictionary<string, float>();
                var totalWeight = 0f;
                foreach (var entry in table.Entries ?? System.Array.Empty<WeightedEntry>())
                {
                    var id = entry.item != null ? entry.item.GetId() : "<null>";
                    expectedWeights[id] = expectedWeights.GetValueOrDefault(id) + entry.weight;
                    totalWeight += entry.weight;
                }

                var ids = counts.Keys.Union(expectedWeights.Keys).ToList();
                var nameWidth = Mathf.Max(8, ids.Count > 0 ? ids.Max(id => id.Length) : 0);

                var sb = new StringBuilder();
                sb.AppendLine($"Table: {table.name} | Picks: {picks} | Picker: {picker}");
                sb.AppendLine($"{"Item".PadRight(nameWidth)} | {"Count",8} | {"Actual %",9} | {"Expected %",10} | {"Delta",8}");
                sb.AppendLine(new string('-', nameWidth + 47));

                foreach (var id in ids.OrderByDescending(id => counts.GetValueOrDefault(id)))
                {
                    var count = counts.GetValueOrDefault(id);
                    var actual = 100f * count / picks;
                    var expected = totalWeight > 0f ? 100f * expectedWeights.GetValueOrDefault(id) / totalWeight : 0f;
                    sb.AppendLine($"{id.PadRight(nameWidth)} | {count,8} | {actual,8:F2}% | {expected,9:F2}% | {(actual - expected).ToString("+0.00;-0.00;0.00"),7}%");
                }

                return sb.ToString();
            }
            finally
            {
                DestroyImmediate(service);
            }
        }
    }
}
