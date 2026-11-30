using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryManagement : MonoBehaviour
{
    Dictionary<ItemSO, int> inventory = new Dictionary<ItemSO, int>();

    public int maxStackSize;
    public ItemSO test;

    private void Start()
    {
        //tests add items
        AddItem(test);
        //tests if max items works
        inventory[test] = 32;
        AddItem(test);
        //tests remove items
        RemoveItem(test);
    }

    public bool CanAddItem(ItemSO item, int amount = 1)
    {
        //loop door de dictionary en kijk of item er al in zit. zo ja checkt die de stack size. als die minder is dan de max, word die toegevoegd. zo niet word die niet toegevoegd

        if (inventory.ContainsKey(item))
        {
            inventory.TryGetValue(item, out int value);

            if (value == maxStackSize)
            {
                Debug.Log("cant add " + item);
                return false;
            }
            else return true;
        }
        else return true;
    }
    
    public void AddItem(ItemSO item, int amount = 1)
    {
        //calls canAddItem
        //if it returns yes, it comes in the dictionary
        if (CanAddItem(item, amount))
        {
            if (inventory.ContainsKey(item))
            {
                inventory[item] += amount;
                Debug.Log("Added " + amount + " To " + item);
            }
            else
            {
                inventory.Add(item, amount);
                Debug.Log("Added " + item);
            }
        }
    }

    public bool HasItem(ItemSO item, int amount = 1)
    {
        //checks if item is there. if so, it returns true else returns false
        if (inventory.ContainsKey(item))
        {
            Debug.Log("Has Item");
            return true;
        }
        else
        {
            Debug.Log("Doesnt have item");
            return false;
        }
    }

    public void RemoveItem(ItemSO item, int amount = 1)
    {
        //removes single item if its more than 1 in the stack, otherwise remove key entirely
        //item.remove()

        if (HasItem(item, amount))
        {
            inventory.TryGetValue(item, out int value);
            if (value > 1)
            {
                inventory[item]-= amount;
                Debug.Log("Lowered count of " + item + " by " + amount);
            }
            else
            {
                inventory.Remove(item);
                Debug.Log("Removed " + item);
            }
        }
    }
}
