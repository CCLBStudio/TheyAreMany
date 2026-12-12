using System;

namespace CCLBStudio.RNG
{
    public class AliasSumPicker : IPicker
    {
        public PickerType Type => PickerType.AliasSum;

        private IRngItem[] items;
        private float[] prob;
        private int[] alias;

        public void Rebuild(WeightedEntry[] entries)
        {
            int n = entries.Length;
            items = new IRngItem[n];
            prob = new float[n];
            alias = new int[n];
            float sum = 0f;
            float[] scaled = new float[n];

            for (int i = 0; i < n; i++)
            {
                items[i] = entries[i].item;
                scaled[i] = entries[i].weight;
                sum += scaled[i];
            }
            
            if(sum <= 0f || n == 0)
            {
                return;
            }
            
            for(int i = 0; i < n; i++)
            {
                scaled[i] = scaled[i] * n / sum;
            }
            
            int[] small = new int[n];
            int[] large = new int[n];
            int smallCount = 0;
            int largeCount = 0;
            
            for(int i = 0; i < n; i++)
            {
                if(scaled[i] < 1f)
                {
                    small[smallCount++] = i;
                }
                else
                {
                    large[largeCount++] = i;
                }
            }

            while (smallCount > 0 && largeCount > 0)
            {
                int s = small[--smallCount];
                int l = large[--largeCount];
                prob[s] = scaled[s];
                alias[s] = l;
                scaled[l] = (scaled[l] + scaled[s]) - 1f;
                
                if(scaled[l] < 1f)
                {
                    small[smallCount++] = l;
                }
                else
                {
                    large[largeCount++] = l;
                }
            }

            while (largeCount > 0)
            {
                int i = large[--largeCount];
                prob[i] = 1f;
                alias[i] = i;
            }
            
            while( smallCount > 0)
            {
                int i = small[--smallCount];
                prob[i] = 1f;
                alias[i] = i;
            }
        }
        
        public IRngItem Pick(Random rng)
        {
            if(items == null || items.Length == 0)
            {
                return null;
            }
            
            int i = rng.Next(items.Length);
            return rng.NextDouble() < prob[i] ? items[i] : items[alias[i]];
        }
    }
}