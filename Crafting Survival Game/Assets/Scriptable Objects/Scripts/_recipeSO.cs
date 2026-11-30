using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "_recipeSO", menuName = "ScriptableObjects/_recipeSO")]
public class _recipeSO : ScriptableObject
{
    public CraftingStationType craftingStationType;
    
    [Serializable]
    public struct Ingredient
    {
        public ItemSO item;
        public int amount;
    }
    
    [Header("Input")]
    public List<Ingredient> ingredients = new ();
    
    [Header("Output")]
    public Ingredient result;

    public enum CraftingStationType
    {
        None,
        Workbench,
        Cooking
    }
}
