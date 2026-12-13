public interface IRandomSource
{
    int Next(int maxExclusive);
}

public sealed class UnityRandomSource : IRandomSource
{
    public int Next(int maxExclusive) => UnityEngine.Random.Range(0, maxExclusive);
}

public sealed class LootTable
{
    private readonly IRandomSource rng;
    public LootTable(IRandomSource rng) { this.rng = rng; }

    public Item Drop()
    {
        int roll = rng.Next(2);
        return roll == 0 ? (Item)new Potion("potion") : new Weapon("sword");
    }
}