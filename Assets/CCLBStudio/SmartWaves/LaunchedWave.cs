using CCLBStudio.Utils;
using UnityEngine;

namespace CCLBStudio.SmartWaves
{
    public class LaunchedWave
    {
        private readonly ComputedWave _wave;
        private readonly WaveRunner _runner;
        private int _totalSpawned;
        private int _currentEnemyIndex;
        private int _currentEnemySpawnCount;
        private float _timer;
        
        public LaunchedWave(WaveRunner runner, ComputedWave wave)
        {
            _wave = wave;
            _runner = runner;
        }

        public bool IsCompleted()
        {
            return _totalSpawned >= _wave.TotalCount;
        }

        internal void Tick()
        {
            if(_timer > 0)
            {
                _timer -= Time.deltaTime;
                if(_timer > 0)
                {
                    return;
                }
            }
            
            if(!_wave.Enemies.IsIndexValid(_currentEnemyIndex))
            {
                Debug.LogError($"Invalid enemy index {_currentEnemyIndex} for wave {_wave.Index}");
                ForceComplete(); // forcing completion to avoid infinite loop
                return;
            }

            if (_wave.Enemies[_currentEnemyIndex].count <= _currentEnemySpawnCount)
            {
                _currentEnemyIndex++;
                _currentEnemySpawnCount = 0;
            }
            
            if(!_wave.Enemies.IsIndexValid(_currentEnemyIndex))
            {
                ForceComplete();
                return;
            }
            
            var unit = _wave.Enemies[_currentEnemyIndex];
            var possibleSpawnPoints = _runner.GetSpawnPointForCategory(unit.profile.Category);
            
            if(possibleSpawnPoints.Count == 0)
            {
                Debug.LogError($"No spawn points available for category {unit.profile.Category} in wave {_wave.Index}");
                ForceComplete(); // forcing completion to avoid infinite loop
                return;
            }
            
            var spawnPoint = possibleSpawnPoints.PickRandom();
            unit.profile.Provide()?.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
            
            _totalSpawned++;
            _currentEnemySpawnCount++;
            _timer = 1f / _runner.Config.GetSpawnRateForWave(_wave.Index);
        }
        
        private void ForceComplete()
        {
            _totalSpawned = _wave.TotalCount;
        }
    }
}