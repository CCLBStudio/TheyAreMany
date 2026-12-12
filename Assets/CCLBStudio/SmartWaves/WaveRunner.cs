using System;
using System.Collections.Generic;
using System.Linq;
using CCLBStudio.DependencyInjection;
using CCLBStudio.GlobalUpdater;
using CCLBStudio.RNG;
using UnityEngine;

namespace CCLBStudio.SmartWaves
{
    public partial class WaveRunner : InjectedMonoBehaviour, IUpdate
    {
        public WaveConfig Config => config;
        
        [SerializeField] private WaveConfig config;
        [SerializeField] private bool autoLaunchNextWave = true;
        [SerializeField] private Dictionary<EnemyCategoryId, List<Transform>> spawnPoints = new();
        
        [Inject] private RngService _rngService;
        private WaveBuilder _waveBuilder;
        private readonly List<LaunchedWave> _launchedWaves = new();
        private bool _requireLaunchedRefresh;
        private float _nextWaveTimer;
        private LaunchedWave _lastLaunchedWave;

        protected override void Awake()
        {
            base.Awake();
            GlobalUpdater.GlobalUpdater.RegisterUpdate(this);
        }

        public void LaunchNextWave()
        {
            try
            {
                ValidateAndLaunchNext();
            }
            catch (Exception e)
            {
                Debug.LogError($"WaveRunner: Exception while launching next wave: {e.Message}");
            }
        }
        
        public List<Transform> GetSpawnPointForCategory(EnemyCategoryId categoryId)
        {
            return spawnPoints.TryGetValue(categoryId, out var points) ? points : new List<Transform>();
        }

        private void ValidateAndLaunchNext()
        {
            Validate();
            
            _waveBuilder ??= new WaveBuilder(_rngService);
            var wave = _waveBuilder.BuildNextWave(config);
            _launchedWaves.Add(new LaunchedWave(this, wave));
            _lastLaunchedWave = _launchedWaves[^1];
            _nextWaveTimer = config.GetTimeBetweenWaves();
        }
        
        private void TickNextWaveTimer()
        {
            if(!autoLaunchNextWave || _nextWaveTimer <= 0 || _lastLaunchedWave == null || !_lastLaunchedWave.IsCompleted())
            {
                return;
            }
            
            _nextWaveTimer -= Time.deltaTime;
            if (_nextWaveTimer <= 0)
            {
                ValidateAndLaunchNext();
            }
        }

        private void Validate()
        {
            if (!config)
            {
                throw new Exception("WaveRunner: No WaveConfig assigned.");
            }
            
            if(spawnPoints.Count == 0)
            {
                throw new Exception("WaveRunner: No spawn points assigned.");
            }
            
            if(spawnPoints.Any(x => x.Value.Count == 0 || x.Value.Any(y => !y)))
            {
                throw new Exception("WaveRunner: Some spawn points are null or empty.");
            }
        }

        public void Tick()
        {
            TickNextWaveTimer();
            
            foreach (var launchedWave in _launchedWaves)
            {
                if(launchedWave.IsCompleted())
                {
                    _requireLaunchedRefresh = true;
                    continue;
                }
                
                launchedWave.Tick();
            }
            
            if(_requireLaunchedRefresh)
            {
                _launchedWaves.RemoveAll(x => x.IsCompleted());
                _requireLaunchedRefresh = false;
            }
        }
    }
}