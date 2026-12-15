using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CookingStation : MonoBehaviour
{
    public static CookingStation ActiveStation { get; private set; }

    public event Action OnPotChanged;
    public event Action<Item, bool> OnDishCooked;

    [Header("Fallback Output")]
    [Tooltip("Produced when the 2x2 combination doesn't match any recipe.")]
    [SerializeField] private Item dubiousStewItem;
    [SerializeField] private float defaultCookDuration = 2.5f;

    [Header("Interaction")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private GameObject cookingCanvas;
    [SerializeField] private GameObject interactPrompt;

    private readonly Item[] slots = new Item[4];
    private bool playerInRange;

    public bool IsOpen { get; private set; }
    public bool IsCooking { get; private set; }
    public float CookProgress { get; private set; }
    public Item[] Slots => slots;

    private void Start()
    {
        if (cookingCanvas != null) cookingCanvas.SetActive(false);
        if (interactPrompt != null) interactPrompt.SetActive(false);
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            ToggleMenu(!IsOpen);
        }

        if (IsOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu(false);
        }
    }

    public void ToggleMenu(bool open)
    {
        if (!open && IsCooking) return;

        IsOpen = open;
        ActiveStation = IsOpen ? this : (ActiveStation == this ? null : ActiveStation);

        if (cookingCanvas != null) cookingCanvas.SetActive(IsOpen);
        if (interactPrompt != null) interactPrompt.SetActive(!IsOpen && playerInRange);

        if (IsOpen)
        {
            if (Inventory.Instance != null && !Inventory.Instance.isOpen)
            {
                Inventory.Instance.isOpen = true;
                if (Inventory.Instance.inventoryCanvas != null)
                {
                    Inventory.Instance.inventoryCanvas.SetActive(true);
                }
            }
            OnPotChanged?.Invoke();
        }
        else
        {
            ReturnAllIngredientsToInventory();
        }
    }

    public bool TryAddIngredientFromInventory(string inventoryId, Item item)
    {
        if (IsCooking || item == null) return false;

        int emptyIndex = GetFirstEmptySlot();
        if (emptyIndex == -1) return false;

        if (Inventory.Instance.RemoveItemById(inventoryId))
        {
            slots[emptyIndex] = item;
            SoundManager.PlaySound(SoundType.ItemPickup);
            OnPotChanged?.Invoke();
            return true;
        }
        return false;
    }

    public void RemoveIngredientAtSlot(int slotIndex)
    {
        if (IsCooking || slotIndex < 0 || slotIndex >= slots.Length) return;
        if (slots[slotIndex] == null) return;

        Item itemToReturn = slots[slotIndex];
        if (Inventory.Instance != null && Inventory.Instance.AddItem(itemToReturn))
        {
            slots[slotIndex] = null;
            SoundManager.PlaySound(SoundType.ItemDrop);
            OnPotChanged?.Invoke();
        }
    }

    public void ReturnAllIngredientsToInventory()
    {
        if (IsCooking || Inventory.Instance == null) return;

        bool changed = false;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
            {
                Inventory.Instance.AddItem(slots[i]);
                slots[i] = null;
                changed = true;
            }
        }

        if (changed) OnPotChanged?.Invoke();
    }

    public bool TryAutoFillRecipe(CookingRecipe recipe)
    {
        if (IsCooking || recipe == null || Inventory.Instance == null) return false;

        ReturnAllIngredientsToInventory();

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
                return false;
            }
        }

        int slotIdx = 0;
        foreach (Item req in recipe.ingredients)
        {
            if (req == null || slotIdx >= slots.Length) continue;
            if (Inventory.Instance.TryTakeOneItem(req, out _))
            {
                slots[slotIdx++] = req;
            }
        }

        OnPotChanged?.Invoke();
        return true;
    }

    public bool HasAnyIngredients()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null) return true;
        }
        return false;
    }

    private int GetFirstEmptySlot()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null) return i;
        }
        return -1;
    }

    public CookingRecipe GetCurrentMatchedRecipe()
    {
        if (!HasAnyIngredients() || RecipeBookManager.Instance == null) return null;
        return RecipeBookManager.Instance.FindMatchingRecipe(slots);
    }

    public void StartCooking()
    {
        if (IsCooking || !HasAnyIngredients() || Inventory.Instance == null) return;
        StartCoroutine(CookRoutine());
    }

    private IEnumerator CookRoutine()
    {
        IsCooking = true;
        CookProgress = 0f;

        CookingRecipe matchedRecipe = GetCurrentMatchedRecipe();
        float duration = matchedRecipe != null ? matchedRecipe.cookDuration : defaultCookDuration;

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = null;
        }
        OnPotChanged?.Invoke();

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            CookProgress = duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;
            OnPotChanged?.Invoke();
            yield return null;
        }

        bool isNewDiscovery = false;
        Item outputItem;
        int outputAmount;

        if (matchedRecipe != null && matchedRecipe.resultItem != null)
        {
            outputItem = matchedRecipe.resultItem;
            outputAmount = matchedRecipe.resultAmount;
            if (RecipeBookManager.Instance != null)
            {
                isNewDiscovery = RecipeBookManager.Instance.DiscoverRecipe(matchedRecipe);
            }
        }
        else
        {
            outputItem = dubiousStewItem;
            outputAmount = 1;
        }

        if (outputItem != null)
        {
            for (int i = 0; i < outputAmount; i++)
            {
                Inventory.Instance.AddItem(outputItem);
            }
        }

        SoundManager.PlaySound(SoundType.ItemPickup);

        IsCooking = false;
        CookProgress = 0f;
        OnPotChanged?.Invoke();
        OnDishCooked?.Invoke(outputItem, isNewDiscovery);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Inventory>() != null || other.CompareTag("Player"))
        {
            playerInRange = true;
            if (!IsOpen && interactPrompt != null) interactPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<Inventory>() != null || other.CompareTag("Player"))
        {
            playerInRange = false;
            if (interactPrompt != null) interactPrompt.SetActive(false);
            if (IsOpen) ToggleMenu(false);
        }
    }
}