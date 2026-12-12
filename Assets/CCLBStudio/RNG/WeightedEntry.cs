using System;
using UnityEngine;

namespace CCLBStudio.RNG
{
    [Serializable]
    public struct WeightedEntry
    {
        [SerializeReference] public IRngItem item;
        [Min(0f)]
        public float weight;
    }
}