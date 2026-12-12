namespace CCLBStudio.RNG
{
    public interface IPicker
    {
        public PickerType Type { get; }
        void Rebuild(WeightedEntry[] entries);
        IRngItem Pick(System.Random rng);
    }
}