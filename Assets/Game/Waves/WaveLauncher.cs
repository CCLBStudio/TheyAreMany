using CCLBStudio.SmartWaves;
using UnityEngine;

namespace Game.Waves
{
    public class WaveLauncher : MonoBehaviour
    {
        private void Start()
        {
            if(TryGetComponent(out WaveRunner waveRunner))
            {
                waveRunner.LaunchNextWave();
            }

            Destroy(this);
        }
    }
}
