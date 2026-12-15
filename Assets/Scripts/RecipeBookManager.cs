using System;
using System.Collections.Generic;
using UnityEngine;

public class RecipeBookManager : MonoBehaviour, ISavable
{
    public static RecipeBookManager Instance { get; private set; }

    public event Action<CookingRecipe> OnRecipeDiscovered;

    [Header("All Recipes in Game (Auto-populated in Editor)")]
    [SerializeField] private CookingRecipe[] allRecipes;

    private readonly HashSet<string> discoveredRecipeIds = new HashSet<string>();

    public IReadOnlyList<CookingRecipe> AllRecipes => allRecipes;

#if UNITY_EDITOR
    private void OnValidate()
    {
        string[] guids = UnityEditor.AssetDatabase.FindAssets("t:CookingRecipe");
        allRecipes = new CookingRecipe[guids.Length];
        for (int i = 0; i < guids.Length; i++)
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[i]);
            allRecipes[i] = UnityEditor.AssetDatabase.LoadAssetAtPath<CookingRecipe>(path);
        }
    }
#endif

    private void Awake()
    {
        Instance = this;
    }

    private string GetKey(CookingRecipe recipe)
    {
        if (recipe == null) return "";
        return !string.IsNullOrWhiteSpace(recipe.recipeId) ? recipe.recipeId : recipe.name;
    }

    public bool IsDiscovered(CookingRecipe recipe)
    {
        if (recipe == null) return false;
        return discoveredRecipeIds.Contains(GetKey(recipe));
    }

    public bool DiscoverRecipe(CookingRecipe recipe)
    {
        if (recipe == null) return false;
        string key = GetKey(recipe);
        if (string.IsNullOrEmpty(key)) return false;

        if (discoveredRecipeIds.Add(key))
        {
            OnRecipeDiscovered?.Invoke(recipe);
            return true;
        }
        return false;
    }

    public CookingRecipe FindMatchingRecipe(Item[] potSlots)
    {
        if (allRecipes == null) return null;
        foreach (CookingRecipe recipe in allRecipes)
        {
            if (recipe != null && recipe.Matches(potSlots))
            {
                return recipe;
            }
        }
        return null;
    }

    // --- ISavable Implementation ---
    [Serializable]
    private struct RecipeBookSaveData
    {
        public List<string> discoveredIds;
    }

    public object save()
    {
        return new RecipeBookSaveData
        {
            discoveredIds = new List<string>(discoveredRecipeIds)
        };
    }

    public void load(object data)
    {
        var saveData = (RecipeBookSaveData)data;
        discoveredRecipeIds.Clear();

        if (saveData.discoveredIds != null)
        {
            foreach (string id in saveData.discoveredIds)
            {
                if (!string.IsNullOrEmpty(id))
                {
                    discoveredRecipeIds.Add(id);
                }
            }
        }
    }
}