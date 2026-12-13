using System;
using UnityEngine;

public interface ICooldown
{
    bool IsReady { get; }
    float Remaining { get; }
    void Trigger();
    void Tick(float deltaTime);
}

public sealed class Cooldown : ICooldown
{
    private readonly float duration;
    private float elapsed;

    public Cooldown(float duration)
    {
        if (duration < 0f)
        {
            throw new ArgumentException("Кулдаун < 0");
        }
        this.duration = duration;
        this.elapsed = duration; // изначально готов
    }

    public bool IsReady => elapsed >= duration;
    public float Remaining => Mathf.Max(0f, duration - elapsed);

    public void Trigger()
    {
        if (!IsReady)
        {
            throw new InvalidOperationException("Кулдаун ещё не прошёл");
        }
        elapsed = 0f;
    }

    public void Tick(float deltaTime) => elapsed += deltaTime;
}