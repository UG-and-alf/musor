using System;
using System.Collections.Generic;

public sealed class InMemoryItemStorage : IItemStorage
{
    private sealed class Entry
    {
        public Item Item;
        public int Count;
    }

    private readonly List<Entry> entries = new List<Entry>();
    private readonly int capacity;

    public InMemoryItemStorage(int capacity)
    {
        if (capacity <= 0) throw new ArgumentException("capacity > 0");
        this.capacity = capacity;
    }

    public int Capacity => capacity;
    public int UsedSlots => entries.Count;

    public bool TryAdd(Item item, int count)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        if (count <= 0) throw new ArgumentException("count > 0");

        if (item.IsStackable)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Item.Id == item.Id)
                {
                    entries[i].Count += count;
                    return true;
                }
            }
        }

        if (entries.Count >= capacity) return false;
        entries.Add(new Entry { Item = item, Count = count });
        return true;
    }

    public bool TryRemove(string id)
    {
        if (id == null) throw new ArgumentNullException(nameof(id));
        for (int i = 0; i < entries.Count; i++)
        {
            if (entries[i].Item.Id == id)
            {
                entries.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    public Item GetAt(int index)
        => index >= 0 && index < entries.Count ? entries[index].Item : null;

    public int CountAt(int index)
        => index >= 0 && index < entries.Count ? entries[index].Count : 0;
}