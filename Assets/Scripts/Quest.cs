using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Quest : MonoBehaviour
{
    public float totalValue;

    [Range(1, 5)] public int minAmount = 3;
    [Range(5, 10)] public int maxAmount = 7;
    public int amount;

    [Header("References")]
    public CoinHolder coinHolder;
    public Button completeQuestButton;

    [Header("Quest Items")]
    public Item[] possibleItems;
    private Item selectedItem;

    public TextMeshProUGUI textMeshProUGUI;

    private int lastKnownCount = -1;

    private void Start()
    {
        if (completeQuestButton != null)
        {
            completeQuestButton.onClick.AddListener(TryCompleteQuest);
        }

        GenerateQuest();
    }

    private void Update()
    {
        if (Inventory.Instance == null || selectedItem == null) return;

        int currentCount = Inventory.Instance.GetItemCount(selectedItem);

        // Only update the UI and button state when the item count changes
        if (currentCount != lastKnownCount)
        {
            lastKnownCount = currentCount;
            UpdateQuestUI(currentCount);

            if (completeQuestButton != null)
            {
                completeQuestButton.interactable = currentCount >= amount;
            }
        }
    }

    public void GenerateQuest()
    {
        int randomItem = Random.Range(0, possibleItems.Length);
        selectedItem = possibleItems[randomItem];

        amount = Random.Range(minAmount, maxAmount + 1);
        totalValue = selectedItem.value * amount;

        lastKnownCount = Inventory.Instance != null ? Inventory.Instance.GetItemCount(selectedItem) : 0;
        UpdateQuestUI(lastKnownCount);

        if (completeQuestButton != null)
        {
            completeQuestButton.interactable = lastKnownCount >= amount;
        }
    }

    private void UpdateQuestUI(int currentCount)
    {
        string itemName = string.IsNullOrWhiteSpace(selectedItem.displayName) ? selectedItem.id : selectedItem.displayName;

        // Turns green (#00D118) when enough items are collected, stays red (#A80000) while in progress
        string progressColor = currentCount >= amount ? "#00D118" : "#A80000";

        textMeshProUGUI.text = $"Obtain <b><color=#A80000>{amount}</color></b> amount of <u><color=#8E9297>{itemName}</color></u>\n" +
                               $"Progress: <b><color={progressColor}>{currentCount} / {amount}</color></b>\n\n" +
                               $"The <i><color=#00D118>reward</color></i> will be <b><color=#38BDF8>{totalValue}</color></b> Coins.";
    }

    public void TryCompleteQuest()
    {
        if (Inventory.Instance == null || selectedItem == null) return;

        if (Inventory.Instance.ConsumeItems(selectedItem, amount))
        {
            if (coinHolder != null)
            {
                coinHolder.coins += totalValue;
            }

            GenerateQuest();
        }
    }
}