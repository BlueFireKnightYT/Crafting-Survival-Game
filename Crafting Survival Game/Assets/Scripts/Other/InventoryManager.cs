using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    //Uitbreiding op dit script zal mogelijk zijn om het stackable te maken, een limiet te stellen aan de hoeveelheid items die de speler op kan pakken

    private int usedSlots = 0;

    //Wordt nu gevuld vanuit InventoryUI
    public int maxSlots = 20;

    [SerializeField] private Dictionary<ItemSO, int> inventory = new Dictionary<ItemSO, int>();

    public IReadOnlyDictionary<ItemSO, int> Inventory => inventory;

    public bool RemoveItem(ItemSO item, int amount = 1)
    {
        if (!HasItem(item, amount))
            return false;
        inventory[item] -= amount;
        if (inventory[item] <= 0)
            inventory.Remove(item);
        return true;
    }

    public void AddItem(ItemSO item, int amount = 1)
    {
        if (!CanAddItem(item, amount))
        {
            Debug.Log("No more space for " + item.itemName);
            return;
        }

        if (inventory.ContainsKey(item))
            inventory[item] += amount; 
        else
            inventory[item] = amount;

        Debug.Log("Collected " + item.itemName + " amount " + amount);
    }
    public bool HasItem(ItemSO item, int amount = 1)
    {
        return inventory.ContainsKey(item) && inventory[item] >= amount;
    }

    private bool CanAddItem(ItemSO item, int amount = 1)
    {
        int usedSlots = 0;
        //We gaan door onze inventory heen om te kijken of er plek is en we berekenen het huidig aantal gebruikte stacks
        foreach (var entry in inventory)
        {

            // stacksize moet minimaal 1 zijn om deling door nul te voorkomen
            int stackSize = Mathf.Max(1, entry.Key.maxAmountToCarry);
            // We berekenen elke inventory entry om te kijken hoeveel stacks ze representeren
            usedSlots += Mathf.CeilToInt((float)entry.Value / stackSize);
        }

        // Nu berekenen hoeveel slots we over hebben
         int freeSlots = maxSlots - usedSlots;

        // Nu moeten we kijken hoeveel slots het nieuwe item nodig heeft
        int currentAmount = 0;

        // Halen huidig aantal op van het item wat we willen toevoegen
        inventory.TryGetValue(item, out currentAmount);

        // We berekenen weer wat de stacksize is. Het is misschien
        int stackSizeItem = Mathf.Max(1, item.maxAmountToCarry);

        // Bereken het aantal stacks wat het huidige item inneemt
        int currentStacks = Mathf.CeilToInt((float)currentAmount / stackSizeItem);
        // Bereken het aantal stacks wat het item+nog toe te voegen item inneemt
        int newStacks = Mathf.CeilToInt((float)(currentAmount + amount) / stackSizeItem);

        //Bereken hoeveel extra slots we nodig hebben
        int extraSlotsNeeded = newStacks - currentStacks;



        // Past het?
        return extraSlotsNeeded <= freeSlots;

    }
}
