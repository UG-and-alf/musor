public sealed class FixedRandom : IRandomSource
{
    private readonly int value;
    public FixedRandom(int value) { this.value = value; }
    public int Next(int maxExclusive) => value;
}