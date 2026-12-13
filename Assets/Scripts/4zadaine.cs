using System;
using UnityEngine;
using UnityEngine.TextCore.Text;


public sealed class IItem
{
    private readonly IItemEffect effect;
    private readonly IStackRule stackRule;

    public IItem(string id, string name, ItemStats stats, IItemEffect effect, IStackRule stackRule)
    {
        if (effect == null)
        {
            throw new ArgumentNullException("Эффект не существует\n");
        }
        this.effect = effect;
        if (stackRule ==null)
        {
            throw new ArgumentNullException("Правило не существует\n");
        }
        this.stackRule = stackRule;
    }

    public IItemEffect Effect => effect;
    public IStackRule StackRule => stackRule;
}

public interface IItemEffect
{
    void Apply(Character target);
}

public sealed class HealEffect : IItemEffect
{
    private readonly int amount;
    public HealEffect(int amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Лечение <= 0");
        }
        this.amount = amount;
    }
    public void Apply(Character target) => Debug.Log("Использован отхил");
}

public interface IStackRule
{
    bool CanStack { get; }
    int MaxStack { get; }
}

public sealed class NoStack : IStackRule
{
    public bool CanStack => false;
    public int MaxStack => 1;
}

public sealed class Stackable : IStackRule
{
    private readonly int max;
    public Stackable(int max)
    {
        if (max <= 0)
        {
            throw new ArgumentException("Лимит <= 0");
        }
        this.max = max;
    }
    public bool CanStack => true;
    public int MaxStack => max;
}