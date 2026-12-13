using System;
using UnityEngine;

public interface IItemStorage
{
    int Capacity { get; }
    int UsedSlots { get; }
    bool TryAdd(Item item, int count);
    bool TryRemove(string id);
    Item GetAt(int index);
    int CountAt(int index);
}

public sealed class Inventory
{
    private readonly float MAX_WEIGHT;
    private readonly IItemStorage storage;
    private readonly ITimeSource time;          // ← НОВОЕ
    private float cur_weight;

    public float checkWeight => cur_weight;
    public float MaxWeight => MAX_WEIGHT;
    public int SlotsCount => storage.Capacity;
    public int UsedSlots => storage.UsedSlots;

    // Конструктор для игры — как раньше. Внутри: ArrayStorage + UnityTimeSource.
    public Inventory(float maxWeight, int slotsCount)
        : this(maxWeight, new ArrayStorage(slotsCount), new UnityTimeSource()) { }

    // Конструктор для тестов хранилища — без подмены времени (берёт UnityTimeSource).
    public Inventory(float maxWeight, IItemStorage storage)
        : this(maxWeight, storage, new UnityTimeSource()) { }

    // Полный конструктор — для тестов с подменой времени.
    public Inventory(float maxWeight, IItemStorage storage, ITimeSource time)
    {
        if (maxWeight <= 0f)
            throw new ArgumentException("Некорректный максимальный вес!\n");
        if (storage == null)
            throw new ArgumentNullException(nameof(storage));
        if (time == null)
            throw new ArgumentNullException(nameof(time));
        MAX_WEIGHT = maxWeight;
        this.storage = storage;
        this.time = time;
        CalculateWeight();
    }

    // ---------- Items ----------
    public Item[] Items()
    {
        var items = new Item[storage.Capacity];
        for (int i = 0; i < storage.Capacity; i++)
            items[i] = storage.GetAt(i);
        return items;
    }

    // ---------- MostExpensive ----------
    public Item MostExpensive()
    {
        float max = -1f;
        Item temp = null;
        for (int i = 0; i < storage.Capacity; i++)
        {
            var it = storage.GetAt(i);
            if (it != null && it.Cost > max)
            {
                max = it.Cost;
                temp = it;
            }
        }
        return temp;
    }

    // ---------- Add ----------
    public void AddItem(Item item) => AddItem(item, 1);

    public void AddItem(Item item, int count)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));
        if (count <= 0)
            throw new ArgumentException("Количество должно быть > 0!");
        if (!item.IsStackable && count > 1)
            throw new ArgumentException("Данный предмет не стакается!\n");

        float projected = cur_weight + item.Weight * count;
        if (projected > MAX_WEIGHT)
            throw new ArgumentException("Превышено значение максимально переносимого веса!\n");

        if (!storage.TryAdd(item, count))
            throw new ArgumentException("Недостаточно слотов!\n");

        CalculateWeight();
    }

    // ---------- Remove ----------
    public void RemoveItem(string id)
    {
        if (id == null)
            throw new ArgumentNullException("Невозможный идентификатор!\n");
        if (!storage.TryRemove(id))
            throw new Exception("Не удалось найти предмет!\n");
        CalculateWeight();
    }

    // ---------- Use / Cooldown ----------
    private readonly System.Collections.Generic.Dictionary<string, Cooldown> cooldowns
        = new System.Collections.Generic.Dictionary<string, Cooldown>();

    public void UseItem(string id)
    {
        if (id == null)
            throw new ArgumentNullException("Невозможный идентификатор!\n");

        int slot = FindSlotById(id);
        if (slot < 0)
            throw new Exception("Не удалось найти предмет!\n");

        if (storage.GetAt(slot) is not IUsable usable)
            throw new ArgumentException("Предмет нельзя использовать!\n");

        var cd = GetCooldown(id, usable);
        if (cd != null && !cd.IsReady)
            throw new InvalidOperationException($"Кулдаун: {cd.Remaining:0.0}с\n");

        usable.Use();
        cd?.Trigger();

        RemoveItem(id);
    }

    // ---------- Tick ----------
    // Для игры: тик по UnityTimeSource.
    public void Tick() => Tick(time.DeltaTime);

    // Для тестов и обратной совместимости: явный deltaTime.
    public void Tick(float deltaTime)
    {
        for (int i = 0; i < storage.Capacity; i++)
        {
            var it = storage.GetAt(i);
            if (it is IUsable)
            {
                var cd = GetCooldown(it.Id, (IUsable)it);
                cd?.Tick(deltaTime);
            }
        }
    }

    private Cooldown GetCooldown(string id, IUsable usable)
    {
        if (cooldowns.TryGetValue(id, out var cd)) return cd;
        cd = new Cooldown(usable.CooldownSeconds);
        cooldowns[id] = cd;
        return cd;
    }

    private int FindSlotById(string id)
    {
        for (int i = 0; i < storage.Capacity; i++)
        {
            var it = storage.GetAt(i);
            if (it != null && it.Id == id) return i;
        }
        return -1;
    }

    private void CalculateWeight()
    {
        float w = 0f;
        for (int i = 0; i < storage.Capacity; i++)
        {
            var it = storage.GetAt(i);
            if (it != null) w += it.Weight * storage.CountAt(i);
        }
        cur_weight = w;
    }

    // ============================================================
    // Вложенный ArrayStorage — ваш прежний Slot[] внутри Inventory.
    // ============================================================
    public sealed class ArrayStorage : IItemStorage
    {
        private struct Slot
        {
            public Item item;
            public int count;
        }

        private readonly Slot[] slots;

        public ArrayStorage(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Число слотов должно быть > 0");
            slots = new Slot[capacity];
        }

        public int Capacity => slots.Length;

        public int UsedSlots
        {
            get
            {
                int n = 0;
                for (int i = 0; i < slots.Length; i++)
                    if (slots[i].item != null) n++;
                return n;
            }
        }

        public bool TryAdd(Item item, int count)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (count <= 0) throw new ArgumentException("count > 0");

            if (item.IsStackable)
            {
                for (int i = 0; i < slots.Length; i++)
                {
                    if (slots[i].item != null && slots[i].item.Id == item.Id)
                    {
                        slots[i].count += count;
                        return true;
                    }
                }
            }

            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].item == null)
                {
                    slots[i].item = item;
                    slots[i].count = count;
                    return true;
                }
            }
            return false;
        }

        public bool TryRemove(string id)
        {
            if (id == null) throw new ArgumentNullException(nameof(id));
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].item != null && slots[i].item.Id == id)
                {
                    slots[i].item = null;
                    slots[i].count = 0;
                    return true;
                }
            }
            return false;
        }

        public Item GetAt(int index) => slots[index].item;
        public int CountAt(int index) => slots[index].count;
    }
}