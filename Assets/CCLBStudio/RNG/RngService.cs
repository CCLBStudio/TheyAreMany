using System.Collections.Generic;
using CCLBStudio.DependencyInjection;
using CCLBStudio.Service;
using UnityEngine;
using Random = System.Random;

namespace CCLBStudio.RNG
{
    [CreateAssetMenu(fileName = "RngService", menuName = "CCLB Studio/Loot/Service")]
    [Provide]
    public partial class RngService : AppService
    {
        public PickerType CurrentPickerType { get => _currentPickerType; set => SetCurrentPicker(value); }
        
        [Tooltip("If true, a random seed will be used to initialize the random number generator.")]
        [SerializeField] private bool randomSeed = true;
        [SerializeField] private int seed = 12345;
        [SerializeField] private PickerType defaultPicker = PickerType.PrefixSum;

        private Random _rng;
        private PickerType _currentPickerType;
        private readonly Dictionary<IRngTable, IPicker> _pickers = new();

        public override void Initialize()
        {
            seed = randomSeed ? UnityEngine.Random.Range(0, int.MaxValue) : seed;
            _rng = new Random(seed);
            _currentPickerType = defaultPicker;
        }

        public IRngItem Pick(IRngTable table)
        {
            if (table == null)
            {
                Debug.LogError("IRngTable is null.");
                return null;
            }

            GetPicker(table, out var picker);
            return picker.Pick(_rng);
        }
        
        public IRngItem RebuildAndPick(IRngTable table)
        {
            if (table == null)
            {
                Debug.LogError("IRngTable is null.");
                return null;
            }

            if(GetPicker(table, out var picker))
            {
                return picker.Pick(_rng);
            }
            
            picker.Rebuild(table.Entries);
            return picker.Pick(_rng);
        }
        
        private void SetCurrentPicker(PickerType pickerType)
        {
            _currentPickerType = pickerType;
        }
        
        /// <summary>
        /// Gets the picker for the given loot table. If the picker does not exist, it will be created.
        /// </summary>
        /// <param name="table">The table for which the picker is required</param>
        /// <param name="picker">The picker for the given table</param>
        /// <returns>True if the picker was rebuilt, false otherwise</returns>
        private bool GetPicker(IRngTable table, out IPicker picker)
        {
            if (!_pickers.TryGetValue(table, out picker))
            {
                picker = CreatePicker(_currentPickerType);
                picker.Rebuild(table.Entries);
                _pickers[table] = picker;
                return true;
            }
            
            if(picker.Type != _currentPickerType)
            {
                picker = CreatePicker(_currentPickerType);
                picker.Rebuild(table.Entries);
                _pickers[table] = picker;
                return true;
            }
            
            return false;
        }
        
        private static IPicker CreatePicker(PickerType pickerType)
        {
            return pickerType switch
            {
                PickerType.PrefixSum => new PrefixSumPicker(),
                PickerType.AliasSum => new AliasSumPicker(),
                _ => throw new System.ArgumentOutOfRangeException()
            };
        }
    }
}