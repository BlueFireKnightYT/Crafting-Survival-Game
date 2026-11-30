using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemSO", menuName = "ScriptableObjects/Item", order = 10)]
public class ItemSO : ScriptableObject
{
    public string itemName;
    public int maxAmountToCarry;
    public ItemCraftingType itemType;
    public Sprite sprite;
    public GameObject prefab;
}

public enum ItemCraftingType
{
    Ingredient,
    Tool,
    Food
}
