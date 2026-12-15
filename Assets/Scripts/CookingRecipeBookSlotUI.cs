using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CookingRecipeBookSlotUI : MonoBehaviour
{
    [SerializeField] private Image dishIcon;
    [SerializeField] private TMP_Text dishNameText;
    [SerializeField] private Button autoFillButton;

    private CookingRecipe recipe;
    private CookingStation station;

    public void Setup(CookingRecipe targetRecipe, CookingStation targetStation)
    {
        recipe = targetRecipe;
        station = targetStation;

        if (recipe.resultItem != null)
        {
            if (dishIcon != null) dishIcon.sprite = recipe.resultItem.icon;
            if (dishNameText != null) dishNameText.text = recipe.resultItem.displayName;
        }

        if (autoFillButton != null)
        {
            autoFillButton.onClick.RemoveAllListeners();
            autoFillButton.onClick.AddListener(() => station.TryAutoFillRecipe(recipe));
        }

        Refresh();
    }

    public void Refresh()
    {
        if (recipe == null || autoFillButton == null || Inventory.Instance == null) return;

        bool canFill = true;
        foreach (Item req in recipe.ingredients)
        {
            if (req == null) continue;
            int needed = 0;
            foreach (Item r in recipe.ingredients)
            {
                if (r == req) needed++;
            }
            if (Inventory.Instance.GetItemCount(req) < needed)
            {
                canFill = false;
                break;
            }
        }

        autoFillButton.interactable = !station.IsCooking && canFill;
    }
}