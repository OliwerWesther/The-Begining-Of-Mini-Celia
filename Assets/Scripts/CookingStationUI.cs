using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CookingStationUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CookingStation station;

    [Header("2x2 Ingredient Grid (4 Slots)")]
    [SerializeField] private Button[] slotButtons = new Button[4];
    [SerializeField] private Image[] slotIcons = new Image[4];

    [Header("Output Box (= Result)")]
    [SerializeField] private Image outputPreviewIcon;
    [SerializeField] private Sprite unknownQuestionMarkSprite;
    [SerializeField] private TMP_Text outputNameText;

    [Header("Controls & Progress")]
    [SerializeField] private Button cookButton;
    [SerializeField] private Button clearButton;
    [SerializeField] private Slider progressBar;

    [Header("Recipe Book Panel")]
    [SerializeField] private Transform recipeBookListParent;
    [SerializeField] private CookingRecipeBookSlotUI recipeBookSlotPrefab;

    private readonly List<CookingRecipeBookSlotUI> spawnedRecipeSlots = new List<CookingRecipeBookSlotUI>();

    private void Awake()
    {
        for (int i = 0; i < slotButtons.Length; i++)
        {
            int index = i;
            if (slotButtons[i] != null)
            {
                slotButtons[i].onClick.AddListener(() => station.RemoveIngredientAtSlot(index));
            }
        }

        if (cookButton != null)
        {
            cookButton.onClick.AddListener(() => station.StartCooking());
        }

        if (clearButton != null)
        {
            clearButton.onClick.AddListener(() => station.ReturnAllIngredientsToInventory());
        }
    }

    private void OnEnable()
    {
        if (station != null)
        {
            station.OnPotChanged += RefreshUI;
            station.OnDishCooked += HandleDishCooked;
        }
        if (RecipeBookManager.Instance != null)
        {
            RecipeBookManager.Instance.OnRecipeDiscovered += HandleRecipeDiscovered;
        }
        if (Inventory.Instance != null)
        {
            Inventory.Instance.OnInventoryChanged += RefreshRecipeBook;
        }

        BuildRecipeBook();
        RefreshUI();
    }

    private void OnDisable()
    {
        if (station != null)
        {
            station.OnPotChanged -= RefreshUI;
            station.OnDishCooked -= HandleDishCooked;
        }
        if (RecipeBookManager.Instance != null)
        {
            RecipeBookManager.Instance.OnRecipeDiscovered -= HandleRecipeDiscovered;
        }
        if (Inventory.Instance != null)
        {
            Inventory.Instance.OnInventoryChanged -= RefreshRecipeBook;
        }
    }

    private void RefreshUI()
    {
        if (station == null) return;

        Item[] slots = station.Slots;
        for (int i = 0; i < 4; i++)
        {
            if (i < slotIcons.Length && slotIcons[i] != null)
            {
                if (slots[i] != null && slots[i].icon != null)
                {
                    slotIcons[i].enabled = true;
                    slotIcons[i].sprite = slots[i].icon;
                }
                else
                {
                    slotIcons[i].enabled = false;
                    slotIcons[i].sprite = null;
                }
            }

            if (i < slotButtons.Length && slotButtons[i] != null)
            {
                slotButtons[i].interactable = !station.IsCooking && slots[i] != null;
            }
        }

        if (!station.HasAnyIngredients())
        {
            if (outputPreviewIcon != null) outputPreviewIcon.enabled = false;
            if (outputNameText != null) outputNameText.text = station.IsCooking ? "Simmering..." : "";
        }
        else
        {
            CookingRecipe matched = station.GetCurrentMatchedRecipe();
            bool known = matched != null && RecipeBookManager.Instance != null && RecipeBookManager.Instance.IsDiscovered(matched);

            if (known && matched.resultItem != null)
            {
                if (outputPreviewIcon != null)
                {
                    outputPreviewIcon.enabled = matched.resultItem.icon != null;
                    outputPreviewIcon.sprite = matched.resultItem.icon;
                }
                if (outputNameText != null) outputNameText.text = matched.resultItem.displayName;
            }
            else
            {
                if (outputPreviewIcon != null)
                {
                    outputPreviewIcon.enabled = unknownQuestionMarkSprite != null;
                    outputPreviewIcon.sprite = unknownQuestionMarkSprite;
                }
                if (outputNameText != null) outputNameText.text = "???";
            }
        }

        if (cookButton != null)
        {
            cookButton.interactable = !station.IsCooking && station.HasAnyIngredients();
        }
        if (clearButton != null)
        {
            clearButton.interactable = !station.IsCooking && station.HasAnyIngredients();
        }
        if (progressBar != null)
        {
            progressBar.gameObject.SetActive(station.IsCooking);
            progressBar.value = station.CookProgress;
        }
    }

    private void HandleDishCooked(Item dish, bool isNewDiscovery)
    {
        if (outputNameText != null && dish != null)
        {
            outputNameText.text = isNewDiscovery
                ? $"New Recipe: {dish.displayName}!"
                : $"Cooked {dish.displayName}!";
        }
    }

    private void HandleRecipeDiscovered(CookingRecipe _)
    {
        BuildRecipeBook();
    }

    private void BuildRecipeBook()
    {
        foreach (var slot in spawnedRecipeSlots)
        {
            if (slot != null) Destroy(slot.gameObject);
        }
        spawnedRecipeSlots.Clear();

        if (RecipeBookManager.Instance == null || recipeBookSlotPrefab == null || recipeBookListParent == null) return;

        foreach (CookingRecipe recipe in RecipeBookManager.Instance.AllRecipes)
        {
            if (recipe == null || !RecipeBookManager.Instance.IsDiscovered(recipe)) continue;

            CookingRecipeBookSlotUI slot = Instantiate(recipeBookSlotPrefab, recipeBookListParent);
            slot.Setup(recipe, station);
            spawnedRecipeSlots.Add(slot);
        }
    }

    private void RefreshRecipeBook()
    {
        foreach (var slot in spawnedRecipeSlots)
        {
            if (slot != null) slot.Refresh();
        }
    }
}