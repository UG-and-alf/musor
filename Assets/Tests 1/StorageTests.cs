using NUnit.Framework;

public class StorageTests
{
    // Стакаемый: длинный конструктор, stacks: true
    private static Potion StackablePotion(string id = "p")
        => new Potion(id, "Potion", 1f, 10f, 1f, stacks: true, 10f);

    // Нестакаемый: короткий конструктор даёт stacks = false
    private static Weapon NonStackableWeapon(string id = "w")
        => new Weapon(id);

    [Test]
    public void Хранилище_не_даёт_превысить_ёмкость()
    {
        var s = new InMemoryItemStorage(2);
        Assert.IsTrue(s.TryAdd(NonStackableWeapon("a"), 1));
        Assert.IsTrue(s.TryAdd(NonStackableWeapon("b"), 1));
        Assert.IsFalse(s.TryAdd(NonStackableWeapon("c"), 1));
    }

    [Test]
    public void Хранилище_стакает_стакаемый_предмет_по_id()
    {
        var s = new InMemoryItemStorage(2);
        Assert.IsTrue(s.TryAdd(StackablePotion("p"), 1));
        Assert.IsTrue(s.TryAdd(StackablePotion("p"), 1));
        Assert.AreEqual(1, s.UsedSlots);
        Assert.AreEqual(2, s.CountAt(0));
    }

    [Test]
    public void Хранилище_не_стакает_нестакаемый_предмет()
    {
        var s = new InMemoryItemStorage(2);
        Assert.IsTrue(s.TryAdd(NonStackableWeapon("w"), 1));
        Assert.IsTrue(s.TryAdd(NonStackableWeapon("w"), 1));
        Assert.AreEqual(2, s.UsedSlots);
    }

    [Test]
    public void Хранилище_удаляет_по_id()
    {
        var s = new InMemoryItemStorage(2);
        s.TryAdd(NonStackableWeapon("a"), 1);
        Assert.IsTrue(s.TryRemove("a"));
        Assert.IsFalse(s.TryRemove("a"));
    }
}