using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CraftingManager : MonoBehaviour
{
    private InventoryManager1 playerInventory;
    
    [SerializeField]
    private List<_recipeSO> craftingRecipes; //Voor debug totdat we bijv een recipe uit een buttonclick meekrijgen

    void Awake()
    {
        //Dirty way to get the player's inventory. Eventually research a better way to do this.
        playerInventory = GameObject.Find("Inventory").GetComponent<InventoryManager1>();
    }

    private void Update()
    {
        if (Keyboard.current.uKey.wasPressedThisFrame)
        {
            CraftItem(craftingRecipes[0]);
        }
    }

    public void CraftItem(_recipeSO recipe)
    {
        // 1. Controleer of speler genoeg heeft van alle ingredienten die nodig zijn
        foreach (var ingredients in recipe.ingredients)
        {
            if (!playerInventory.HasItem(ingredients.item, ingredients.amount))
            {
                Debug.Log("te weinig " + ingredients.item.itemName);
                return;
            }
        }

        // 2. Verwijder alle ingredi�nten
        foreach (var ingredients in recipe.ingredients)
        {
            playerInventory.RemoveItem(ingredients.item, ingredients.amount);
        }
        
        // 3. Voeg het resultaat toe
        playerInventory.AddItem(recipe.result.item, recipe.result.amount);
        Debug.Log("Je hebt een" + recipe.result.item.itemName + " gecraft!");
    }
}
