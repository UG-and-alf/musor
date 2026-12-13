using NUnit.Framework;

public class LootTests
{
    [Test]
    public void Выпадает_зелье_при_нуле()
    {
        var loot = new LootTable(new FixedRandom(0));
        Assert.IsInstanceOf<Potion>(loot.Drop());
    }

    [Test]
    public void Выпадает_оружие_при_единице()
    {
        var loot = new LootTable(new FixedRandom(1));
        Assert.IsInstanceOf<Weapon>(loot.Drop());
    }
}