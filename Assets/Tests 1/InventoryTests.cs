using NUnit.Framework;
using System;

public class InventoryTests
{
    private const float MaxWeight = 10f;
    private const int Slots = 3;

    private static Inventory NewInventory() => new Inventory(MaxWeight, Slots);


    [Test]
    public void В_пустой_инвентарь_помещается_предмет()
    {
        var inv = NewInventory();
        inv.AddItem(new Potion("p1", "Зелье", 1f, 10f, 1f, true, 5f));

        Assert.AreEqual(1, CountItems(inv));
    }

    [Test]
    public void Добавление_сверх_числа_слотов_бросает_исключение()
    {
        var inv = NewInventory();
        for (int i = 0; i < Slots; i++)
            inv.AddItem(new Weapon($"w{i}", "Меч", 0.1f, 10f, 1f, false, 5f));

        TestDelegate act = () =>
            inv.AddItem(new Weapon("w3", "Меч", 0.1f, 10f, 1f, false, 5f));

        Assert.Throws<ArgumentException>(act);
    }

    [Test]
    public void Ровно_capacity_слотов_заполняется_успешно()
    {
        var inv = NewInventory();
        for (int i = 0; i < Slots; i++)
            inv.AddItem(new Weapon($"w{i}", "Меч", 0.1f, 10f, 1f, false, 5f));

        Assert.AreEqual(Slots, CountItems(inv));
    }

    [Test]
    public void Предмет_ровно_до_предела_веса_добавляется()
    {
        var inv = NewInventory();
        inv.AddItem(new Weapon("w", "Меч", MaxWeight, 10f, 1f, false, 5f));

        Assert.AreEqual(MaxWeight, inv.checkWeight, 1e-4);
    }

    [Test]
    public void Превышение_предела_веса_бросает_исключение()
    {
        var inv = NewInventory();
        TestDelegate act = () =>
            inv.AddItem(new Weapon("w", "Меч", MaxWeight + 0.01f, 10f, 1f, false, 5f));

        Assert.Throws<ArgumentException>(act);
    }

    [TestCase(1f)]
    [TestCase(5f)]
    [TestCase(9.99f)]
    public void Накопление_веса_в_пределах_допустимо(float weight)
    {
        var inv = NewInventory();
        inv.AddItem(new Weapon("w", "Меч", weight, 10f, 1f, false, 5f));
        Assert.AreEqual(weight, inv.checkWeight, 1e-4);
    }


    [Test]
    public void Выброс_существующего_предмета_освобождает_слот()
    {
        var inv = NewInventory();
        inv.AddItem(new Potion("p", "Зелье", 1f, 10f, 1f, true, 5f));
        inv.RemoveItem("p");

        Assert.AreEqual(0, CountItems(inv));
        Assert.AreEqual(0f, inv.checkWeight, 1e-4);
    }

    [Test]
    public void Выброс_отсутствующего_предмета_бросает_исключение()
    {
        var inv = NewInventory();
        Assert.Throws<Exception>(() => inv.RemoveItem("нет-такого"));
    }

    [Test]
    public void Выброс_null_id_бросает_ArgumentNullException()
    {
        var inv = NewInventory();
        Assert.Throws<ArgumentNullException>(() => inv.RemoveItem(null));
    }


    [Test]
    public void Нестакуемый_предмет_нельзя_добавить_количеством_больше_одного()
    {
        var inv = NewInventory();
        var weapon = new Weapon("w", "Меч", 0.1f, 10f, 1f, false, 5f);

        Assert.Throws<ArgumentException>(() => inv.AddItem(weapon, 2));
    }

    [Test]
    public void Стакуемый_предмет_складывается_в_один_слот()
    {
        var inv = NewInventory();
        var potion = new Potion("p", "Зелье", 0.1f, 10f, 1f, true, 5f);

        inv.AddItem(potion, 5);
        inv.AddItem(potion, 3);

        Assert.AreEqual(1, CountItems(inv));
        Assert.AreEqual(0.8f, inv.checkWeight, 1e-4);
    }


    [Test]
    public void Самый_дорогой_предмет_возвращается_корректно()
    {
        var inv = NewInventory();
        inv.AddItem(new Weapon("cheap", "Меч", 0.1f, 5f, 1f, false, 5f));
        inv.AddItem(new Weapon("pricey", "Меч", 0.1f, 100f, 1f, false, 5f));

        Assert.AreEqual("pricey", inv.MostExpensive().Id);
    }

    [Test]
    public void Самый_дорогой_в_пустом_инвентаре_равен_null()
    {
        Assert.IsNull(NewInventory().MostExpensive());
    }

    private static int CountItems(Inventory inv)
    {
        int n = 0;
        foreach (var it in inv.Items()) if (it != null) n++;
        return n;
    }
}