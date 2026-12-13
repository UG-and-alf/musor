using System;
using Unity.VisualScripting;

public class InventoryManager
{
    public static void InventorySwap(Inventory inventory_1, Inventory inventory_2)
    {
        if (inventory_1 == null || inventory_2 == null)
        {
            throw new ArgumentException("Инвентаря не существует!\n");
        }

        System.Random rand = new System.Random();

        int num;
        int i = 0;
        
        do
        {
            num = rand.Next(0, inventory_1.SlotsCount);
            i++;
        } while ((inventory_1.Items()[num] == null && inventory_2.Items()[num] == null) && i < 100);

        if (i >= 100)
        {
            return;
        }

        Item item;

        Item item1;

        item = inventory_1.Items()[num];
        item1 = inventory_2.Items()[num];

        string id = inventory_2.Items()[num].Id;
        inventory_2.RemoveItem(id);
        inventory_2.AddItem(item);

        id = inventory_1.Items()[num].Id;
        inventory_1.RemoveItem(id);
        inventory_1.AddItem(item1);

        return;
    }
}