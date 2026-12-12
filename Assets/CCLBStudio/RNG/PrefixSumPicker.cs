using System;

namespace CCLBStudio.RNG
{
    public class PrefixSumPicker : IPicker
    {
        private IRngItem[] items;
        private float[] cumulative;
        private float total;

        public PickerType Type => PickerType.PrefixSum;

        public void Rebuild(WeightedEntry[] entries)
        {
            items = new IRngItem[entries.Length];
            cumulative = new float[entries.Length];
            total = 0f;
            
            for(int i = 0; i < entries.Length; i++)
            {
                items[i] = entries[i].item;
                total += entries[i].weight;
                cumulative[i] = total;
            }
        }

        public IRngItem Pick(Random rng)
        {
            if(items == null || items.Length == 0 || total <= 0f)
            {
                return null;
            }
            
            float roll = (float)(rng.NextDouble() * total);
            int lo = 0;
            int hi = cumulative.Length - 1;

            while (lo < hi)
            {
                int mid = (lo + hi) >> 1;
                
                if (cumulative[mid] < roll)
                {
                    lo = mid + 1;
                }
                else
                {
                    hi = mid;
                }
            }
            
            return items[lo];
        }
    }
}