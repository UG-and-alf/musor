using System;
using UnityEngine;

public sealed class ItemStats
{
    private readonly float weight; //1.
    private readonly float cost; //1. //1.
    private readonly float rarity;
    public float Weight => weight;
    public float Cost => cost;

    public ItemStats(float weight, float cost, float rarity)
    {
        if (weight <= 0.0f)
        {
            throw new ArgumentException("Некорректный вес!\n"); //1. 4.
        }
        this.weight = weight;
        if (cost <= 0.0f)
        {
            throw new ArgumentException("Некорректная стоимость!\n"); //1. 4.
        }
        this.cost = cost;
        this.rarity = rarity;
    }
}
