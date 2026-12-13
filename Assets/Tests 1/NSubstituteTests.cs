using NUnit.Framework;
using NSubstitute;
using System;

public class NSubstituteTests
{
    // =========================================================
    // 1. ПОДМЕНА ВРЕМЕНИ (Тест из Задания 3)
    // Было: ручной FixedTimeSource(1f)
    // Стало: NSubstitute
    // =========================================================
    [Test]
    public void Время_снимает_кулдаун_через_NSubstitute()
    {
        // Создаем мок
        var time = Substitute.For<ITimeSource>();
        time.DeltaTime.Returns(1f); // возвращает 1 секунду

        var inv = new Inventory(100f, new InMemoryItemStorage(5), time);
        inv.AddItem(new Potion("p", "Зелье", 1f, 10f, 1f, true, 5f));

        inv.UseItem("p"); // кулдаун 2с
        inv.AddItem(new Potion("p", "Зелье", 1f, 10f, 1f, true, 5f));

        inv.Tick(); // 1с
        Assert.Throws<InvalidOperationException>(() => inv.UseItem("p")); // не готов

        inv.Tick(); // 2с
        Assert.DoesNotThrow(() => inv.UseItem("p")); // готов
    }

    // =========================================================
    // 2. ПОДМЕНА СЛУЧАЙНОСТИ (Тест из Задания 3)
    // Было: ручной FixedRandom(0)
    // Стало: NSubstitute
    // =========================================================
    [Test]
    public void Выпадение_зелья_через_NSubstitute()
    {
        // Создаем мок
        var rng = Substitute.For<IRandomSource>();
        rng.Next(2).Returns(0); // всегда выпадает 0 (зелье)

        var loot = new LootTable(rng);
        var result = loot.Drop();

        Assert.IsInstanceOf<Potion>(result);
    }

    [Test]
    public void Использование_зелья_пишет_в_лог_ровно_один_раз()
    {
        // Создаем мок логгера
        var loggerMock = Substitute.For<ILogger>();

        // Передаем мок в зелье
        var potion = new Potion(loggerMock);

        // Вызываем метод, который должен писать в лог
        potion.Use();

        // ПРОВЕРКА: метод Log был вызван ровно 1 раз с текстом "Зелье выпито\n"
        loggerMock.Received(1).Log("Зелье выпито\n");
    }
}