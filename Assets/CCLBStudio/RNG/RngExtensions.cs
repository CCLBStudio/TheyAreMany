using System;
using UnityEngine;

namespace CCLBStudio.RNG
{
    public static class RngExtensions
    {
        public static WeightedEntry[] FromCurves(IRngItem[] items, AnimationCurve curve)
        {
            if(items.Length <= 0)
            {
                return Array.Empty<WeightedEntry>();
            }
            
            var entries = new WeightedEntry[items.Length];
            var last = Mathf.Max(1, items.Length - 1);
            
            for(int i = 0; i < items.Length; i++)
            {
                var t = items.Length == 1 ? 0f : (float)i / last;
                entries[i] = new WeightedEntry {item = items[i], weight = curve.Evaluate(t)};
            }
            
            return entries;
        }
    }
}