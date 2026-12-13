using System;
using UnityEngine;

public class Demonstrat : MonoBehaviour
{
    InventoryViews inventoryView;
    private void Awake()
    {
        inventoryView = GetComponent<InventoryViews>();
    }

    private void Start()
    {


        //Debug.Log("Создание предметов\n");
        //Potion item = new Potion("potion");
        //item.ToString();
        //Weapon item1 = new Weapon("sword", "Sword", 2.0f, 100.0f, 1.0f, false, 10.0f);
        //item1.ToString();
        //Armor item2 = new Armor("shield", "Shield", 3.0f, 90.0f, 1.0f, false, 5.0f);
        //item2.ToString();
        //Item item3 = new Potion("potion");
        //item3.ToString();
        //Item item4 = new Key("key");


        //Debug.Log("Добавление в инвентарь\n");
        //inventoryView.AddItem(item);
        //inventoryView.AddItem(item1);
        //inventoryView.AddItem(item2);
        //inventoryView.AddItem(item3);
        //Items();

        //Debug.Log("Удаление предмета\n");
        //inventoryView.RemoveItem("sword");

        //Items();

        //Debug.Log("Попытка создать предмет с невозможным весом:\n");

        //try
        //{
        //    Item portion = new Potion("portion", "Portion", 0.0f, 10.0f, 1.0f, true, 2.0f);
        //}
        //catch (Exception e)
        //{
        //    Debug.LogException(e);
        //}

        //Debug.Log("Попытка добавить предмет, превышающий максимальный вес:\n");

        //Item anvil = new Armor("anvil", "Anvil", 9.0f, 100.0f, 1.0f, false, 100.0f);
        //try
        //{
        //    inventoryView.AddItem(anvil);
        //}
        //catch (Exception e)
        //{
        //    Debug.LogException(e);
        //}

        //Debug.Log("Попытка удалить несуществующий предмет:\n");
        //try
        //{
        //    inventoryView.RemoveItem("juio");
        //}
        //catch (Exception e)
        //{
        //    Debug.LogException(e);
        //}

    }

    private void Items()
    {
        for (int i = 0; i < 10; i++)
        {
            if (inventoryView.Items()[i] != null)
            {
                Debug.Log(inventoryView.Items()[i]);
            }
        }
    }
}

