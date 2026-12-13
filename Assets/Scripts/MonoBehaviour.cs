using System;
using UnityEngine;

public class InventoryViews : MonoBehaviour
{
    [SerializeField] private float MAX_WEIGHT = 10.0f;
    [SerializeField] private int SLOTS_COUNT = 10;
    [SerializeField] private float cur_weight;
    [SerializeField] private float cur_weight_1;
    private Inventory inventory;
    private Inventory inventory_1;

    private void Awake()
    {
        inventory = new Inventory(MAX_WEIGHT, SLOTS_COUNT);
        inventory_1 = new Inventory(MAX_WEIGHT, SLOTS_COUNT);
    }

    private void Update()
    {
        cur_weight = inventory.checkWeight;
        cur_weight_1 = inventory_1.checkWeight;

        if (Input.GetKeyDown(KeyCode.E))
        {
            Potion item = new Potion("potion");
            Weapon item_1 = new Weapon("sword", "Sword", 3, 1, 1, false, 10);

            try
            {
                inventory.AddItem(item);
                inventory_1.AddItem(item_1);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            try
            {
                inventory.RemoveItem("potion");
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            try
            {
                InventoryManager.InventorySwap(inventory, inventory_1);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
    }

    public void AddItem(Item item)
    {
        inventory.AddItem(item);
    }

    public void RemoveItem(string id)
    {
        inventory.RemoveItem(id);
    }

    public Item[] Items()
    {
        return inventory.Items();
    }

}
