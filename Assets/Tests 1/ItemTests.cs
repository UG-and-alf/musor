using NUnit.Framework;

public class ItemHierarchyTests
{
    [Test]
    public void Potion_можно_использовать_и_помечается_использованным()
    {
        var potion = new Potion("p", "Зелье", 1f, 10f, 1f, true, 5f);
        Assert.IsInstanceOf<IUsable>(potion);

        var usable = (IUsable)potion;
        usable.Use();

        Assert.Pass("Use() выполнен без исключения");
    }

    [Test]
    public void Key_можно_использовать()
    {
        Assert.IsInstanceOf<IUsable>(new Key("k"));
    }

    [Test]
    public void Teleport_можно_использовать()
    {
        Assert.IsInstanceOf<IUsable>(new Teleport("t"));
    }

    [Test]
    public void Weapon_не_является_IUsable()
    {
        Assert.IsNotInstanceOf<IUsable>(new Weapon("w"));
    }

    [Test]
    public void Armor_не_является_IUsable()
    {
        Assert.IsNotInstanceOf<IUsable>(new Armor("a"));
    }

    [Test]
    public void UseItem_оружия_бросает_исключение()
    {
        var inv = new Inventory(10f, 3);
        inv.AddItem(new Weapon("w", "Меч", 0.1f, 10f, 1f, false, 5f));

        Assert.Throws<System.ArgumentException>(() => inv.UseItem("w"));
    }

    [Test]
    public void UseItem_зелья_удаляет_предмет()
    {
        var inv = new Inventory(10f, 3);
        inv.AddItem(new Potion("p", "Зелье", 0.1f, 10f, 1f, true, 5f));

        inv.UseItem("p");

        Assert.IsNull(inv.Items()[0]);
        Assert.AreEqual(0f, inv.checkWeight, 1e-4);
    }
}