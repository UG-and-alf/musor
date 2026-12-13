using System;
using NUnit.Framework;

public class CooldownTests
{
    [Test]
    public void Новый_кулдаун_готов()
    {
        Assert.IsTrue(new Cooldown(5f).IsReady);
    }

    [TestCase(0f)]
    public void Нулевой_кулдаун_допустим(float d)
    {
        Assert.DoesNotThrow(() => new Cooldown(d));
    }

    [TestCase(-1f)]
    [TestCase(-100f)]
    public void Отрицательный_кулдаун_отклоняется(float d)
    {
        Assert.Throws<ArgumentException>(() => new Cooldown(d));
    }

    [Test]
    public void Trigger_готового_сбрасывает_готовность()
    {
        var cd = new Cooldown(5f);
        cd.Trigger();
        Assert.IsFalse(cd.IsReady);
    }

    [Test]
    public void Trigger_неготового_отклоняется()
    {
        var cd = new Cooldown(5f);
        cd.Trigger();
        Assert.Throws<InvalidOperationException>(() => cd.Trigger());
    }

    [Test]
    public void Tick_до_готовности()
    {
        var cd = new Cooldown(5f);
        cd.Trigger();
        cd.Tick(3f);
        Assert.IsFalse(cd.IsReady);
        Assert.AreEqual(2f, cd.Remaining, 1e-4);
    }

    [Test]
    public void Tick_ровно_duration_делает_готовым()
    {
        var cd = new Cooldown(5f);
        cd.Trigger();
        cd.Tick(5f);
        Assert.IsTrue(cd.IsReady);
        Assert.AreEqual(0f, cd.Remaining, 1e-4);
    }

    [Test]
    public void Remaining_не_уходит_в_минус()
    {
        var cd = new Cooldown(5f);
        cd.Trigger();
        cd.Tick(100f);
        Assert.AreEqual(0f, cd.Remaining, 1e-4);
    }
}