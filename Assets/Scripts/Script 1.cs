using System;
using UnityEngine;

public interface IUsable
{
    void Use();
    float CooldownSeconds { get; }
}

public abstract class Item
{
    public static float MAX_ITEM_WEIGHT = 10.0f;
    static private int itemCount = 0;
    private readonly string name;
    private readonly string id;
    private readonly bool stacks;

    ItemStats stats;

    static public int ItemCount => itemCount;

    public string Id => id;
    public float Weight => stats.Weight;
    public float Cost => stats.Cost;
    public bool IsStackable => stacks;

    public Item(string id)
    {
        if (id == null)
        {
            throw new ArgumentNullException("Невозможное значение идентификатора!\n");
        }
        this.id = id;
        this.name = "uga";
        this.stats = new ItemStats(1, 1, 1);

        itemCount++;
    }

    public Item(string id, string name, float weight, float cost, float rarity, bool stacks)
    {
        if (id == null)
        {
            throw new ArgumentNullException("Невозможное значение идентификатора!\n");
        }
        this.id = id;
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название не может быть пустым!\n");
        }
        this.name = name;

        if (weight > MAX_ITEM_WEIGHT)
        {
            throw new ArgumentException("Некорректный вес!\n");
        }
        this.stats = new ItemStats(weight, cost, rarity);
        this.stacks = stacks;
        itemCount++;
    }

    public sealed override string ToString()
    {
        return $"Предмет {id}: {name} весом {stats.Weight}\n";
    }

    public abstract void Glowing();
}

public class Potion : Item, IUsable
{
    private readonly float strength;
    private bool isUsed = false;
    private readonly ILogger logger;

    // 1. Старый короткий конструктор (для игры) — создаёт стандартный UnityLogger
    public Potion(string id) : base(id)
    {
        strength = 10.0f;
        logger = new UnityLogger();
    }

    // 2. Старый длинный конструктор (для игры) — создаёт стандартный UnityLogger
    public Potion(string id, string name, float weight, float cost, float rarity, bool stacks, float strength)
        : base(id, name, weight, cost, rarity, stacks)
    {
        this.strength = strength;
        logger = new UnityLogger();
    }

    // 3. НОВЫЙ конструктор для тестов (внедрение зависимости ILogger)
    public Potion(ILogger logger) : base("test_potion")
    {
        this.strength = 10f;
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public float CooldownSeconds => 2.0f;

    public void Use()
    {
        logger.Log("Зелье выпито\n");
        isUsed = true;
    }

    public override void Glowing()
    {
        logger.Log("Зелье переливается\n");
    }
}

public class Weapon : Item
{
    private readonly float damage;

    public Weapon(string id) : base(id)
    {
        this.damage = 10.0f;
    }

    public Weapon(string id, string name, float weight, float cost, float rarity, bool stacks, float strength)
        : base(id, name, weight, cost, rarity, stacks)
    {
        this.damage = strength;
    }

    public override void Glowing()
    {
        Debug.Log("Оружие блестит\n");
    }
}

public class Armor : Item
{
    private readonly float armor;

    public Armor(string id) : base(id)
    {
        armor = 10.0f;
    }

    public Armor(string id, string name, float weight, float cost, float rarity, bool stacks, float strength)
        : base(id, name, weight, cost, rarity, stacks)
    {
        this.armor = strength;
    }

    public override void Glowing()
    {
        Debug.Log("Броня сияет\n");
    }
}

public class Key : Item, IUsable
{
    private bool isUsed = false;

    public Key(string id) : base(id) { }

    public Key(string id, string name, float weight, float cost, float rarity, bool stacks, float strength)
        : base(id, name, weight, cost, rarity, stacks) { }

    public float CooldownSeconds => 0f;

    public void Use()
    {
        Debug.Log("Ключ использован\n");
        isUsed = true;
    }

    public override void Glowing()
    {
        Debug.Log("Ключ мерцает\n");
    }
}

public class Teleport : Item, IUsable
{
    private bool isUsed = false;

    public Teleport(string id) : base(id) { }

    public Teleport(string id, string name, float weight, float cost, float rarity, bool stacks, float strength)
        : base(id, name, weight, cost, rarity, stacks) { }

    public float CooldownSeconds => 5.0f;

    public void Use()
    {
        Debug.Log("Свиток использован\n");
        isUsed = true;
    }

    public override void Glowing()
    {
        Debug.Log("Свиток светится\n");
    }
}