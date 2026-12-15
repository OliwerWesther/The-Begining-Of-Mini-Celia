using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "CookingRecipe", menuName = "RumbledCode/Cooking Recipe", order = 2)]
public class CookingRecipe : ScriptableObject
{
    [Header("Identification")]
    [Tooltip("Dont put anything here, it automaticly creates an ID")]
    public string recipeId;
    [Tooltip("Put the Name of the Item/Food.")]
    public string recipeName;

    [Header("Ingredients")]
    public List<Item> ingredients = new List<Item>();

    [Header("Output")]
    [Tooltip("The item that is created.")]
    public Item resultItem;
    [Tooltip("The amount of items created.")]
    [Min(1)] public int resultAmount = 1;
    [Tooltip("The duration it takes before the said item comes to the inventory.")]
    [Min(0.1f)] public float cookDuration = 2.5f;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(recipeId))
        {
            recipeId = Guid.NewGuid().ToString();
            EditorUtility.SetDirty(this);
        }

        if (ingredients.Count > 4)
        {
            ingredients.RemoveRange(4, ingredients.Count - 4);
        }
    }
#endif

    public bool Matches(Item[] potSlots)
    {
        List<Item> provided = new List<Item>(4);
        for (int i = 0; i < potSlots.Length; i++)
        {
            if (potSlots[i] != null) provided.Add(potSlots[i]);
        }

        List<Item> required = new List<Item>(4);
        foreach (var item in ingredients)
        {
            if (item != null) required.Add(item);
        }

        if (required.Count == 0 || provided.Count != required.Count) return false;

        // Match each required item 1-to-1 regardless of slot order
        foreach (Item req in required)
        {
            int idx = provided.IndexOf(req);
            if (idx == -1) return false;
            provided.RemoveAt(idx);
        }

        return provided.Count == 0;
    }
}