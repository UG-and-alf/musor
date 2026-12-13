using NUnit.Framework;
using System;

public abstract class ItemStorageContractTests
{
    // Фабричный метод, который переопределят наследники
    protected abstract IItemStorage Create(int capacity);

    // Вспомогательные методы для создания предметов
    protected static Potion MakePotion(string id = "p") => new Potion(id, "Зелье", 1f, 10f, 1f, true, 5f);
    protected static Weapon MakeWeapon(string id = "w") => new Weapon(id, "Меч", 1f, 10f, 1f, false, 5f);

    // ПРАВИЛО 1: Нельзя добавить больше, чем capacity
    [Test]
    public void Контракт_Нельзя_превысить_емкость()
    {
        var storage = Create(2);
        Assert.IsTrue(storage.TryAdd(MakeWeapon("w1"), 1));
        Assert.IsTrue(storage.TryAdd(MakeWeapon("w2"), 1));

        // Третий предмет не влезает
        Assert.IsFalse(storage.TryAdd(MakeWeapon("w3"), 1));
        Assert.AreEqual(2, storage.UsedSlots);
    }

    // ПРАВИЛО 2: Стакаемые предметы складываются в один слот
    [Test]
    public void Контракт_Стакаемые_предметы_складываются()
    {
        var storage = Create(2);
        Assert.IsTrue(storage.TryAdd(MakePotion("p"), 1));
        Assert.IsTrue(storage.TryAdd(MakePotion("p"), 1));

        Assert.AreEqual(1, storage.UsedSlots, "Должен быть занят 1 слот");
        Assert.AreEqual(2, storage.CountAt(0), "Количество должно быть 2");
    }

    // ПРАВИЛО 3: Нестакаемые предметы занимают новые слоты, даже если id одинаковый
    [Test]
    public void Контракт_Нестакаемые_предметы_не_складываются()
    {
        var storage = Create(2);
        Assert.IsTrue(storage.TryAdd(MakeWeapon("w"), 1));
        Assert.IsTrue(storage.TryAdd(MakeWeapon("w"), 1));

        Assert.AreEqual(2, storage.UsedSlots, "Должно быть занято 2 слота");
    }

    // ПРАВИЛО 4: Удаление освобождает слот, повторное удаление возвращает false
    [Test]
    public void Контракт_Удаление_по_id()
    {
        var storage = Create(2);
        storage.TryAdd(MakeWeapon("w"), 1);

        Assert.IsTrue(storage.TryRemove("w"), "Существующий предмет удаляется");
        Assert.AreEqual(0, storage.UsedSlots);

        Assert.IsFalse(storage.TryRemove("w"), "Повторное удаление возвращает false");
    }

    // ПРАВИЛО 5: GetAt и CountAt для пустого слота возвращают null / 0
    [Test]
    public void Контракт_Пустые_слоты_возвращают_null()
    {
        var storage = Create(3);
        storage.TryAdd(MakeWeapon("w"), 1);

        // Слот 0 занят, слоты 1 и 2 пустые
        Assert.IsNotNull(storage.GetAt(0));
        Assert.IsNull(storage.GetAt(1), "Пустой слот должен быть null");
        Assert.AreEqual(0, storage.CountAt(1), "Количество в пустом слоте = 0");
    }
}