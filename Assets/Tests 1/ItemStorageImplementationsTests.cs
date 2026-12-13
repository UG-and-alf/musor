using NUnit.Framework;

// Тесты для боевого хранилища (ArrayStorage)
public class ArrayStorageTests : ItemStorageContractTests
{
    protected override IItemStorage Create(int capacity)
    {
        // Обращаемся к вложенному классу (если он public/internal)
        return new Inventory.ArrayStorage(capacity);
    }
}

// Тесты для фейкового хранилища (InMemoryItemStorage)
public class InMemoryStorageTests : ItemStorageContractTests
{
    protected override IItemStorage Create(int capacity)
    {
        return new InMemoryItemStorage(capacity);
    }
}