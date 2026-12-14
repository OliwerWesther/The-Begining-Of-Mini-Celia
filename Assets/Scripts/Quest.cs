using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Quest : MonoBehaviour, ISavable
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
    private Item previousItem;

    public TextMeshProUGUI textMeshProUGUI;

    private bool questLoadedFromSave = false;

    private void Start()
    {
        if (completeQuestButton != null)
        {
            completeQuestButton.onClick.AddListener(TryCompleteQuest);
            AddHoverSoundToButton(completeQuestButton);
        }

        if (Inventory.Instance != null)
        {
            Inventory.Instance.OnInventoryChanged += RefreshQuestProgress;
        }

        // Only generate a random quest if SaveManager didn't already load one
        if (!questLoadedFromSave)
        {
            GenerateQuest();
        }
    }

    private void OnDestroy()
    {
        if (Inventory.Instance != null)
        {
            Inventory.Instance.OnInventoryChanged -= RefreshQuestProgress;
        }
    }

    public void GenerateQuest()
    {
        int randomIndex = UnityEngine.Random.Range(0, possibleItems.Length);
        selectedItem = possibleItems[randomIndex];

        if (possibleItems.Length > 1 && selectedItem == previousItem)
        {
            randomIndex = (randomIndex + 1) % possibleItems.Length;
            selectedItem = possibleItems[randomIndex];
        }

        previousItem = selectedItem;

        amount = UnityEngine.Random.Range(minAmount, maxAmount + 1);
        totalValue = selectedItem.value * amount;

        RefreshQuestProgress();
    }

    private void RefreshQuestProgress()
    {
        if (selectedItem == null) return;

        int currentCount = Inventory.Instance != null ? Inventory.Instance.GetItemCount(selectedItem) : 0;

        if (completeQuestButton != null)
        {
            completeQuestButton.interactable = currentCount >= amount;
        }

        string itemName = string.IsNullOrWhiteSpace(selectedItem.displayName) ? selectedItem.id : selectedItem.displayName;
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
                coinHolder.AddCoins(totalValue);
            }

            SoundManager.PlaySound(SoundType.QuestComplete);

            GenerateQuest();
        }
    }

    private void AddHoverSoundToButton(Button targetButton)
    {
        EventTrigger trigger = targetButton.gameObject.GetComponent<EventTrigger>();
        if (trigger == null) trigger = targetButton.gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        entry.callback.AddListener(_ =>
        {
            if (targetButton.interactable)
            {
                SoundManager.PlaySound(SoundType.ButtonHover);
            }
        });
        trigger.triggers.Add(entry);
    }

    // --- ISavable Implementation ---
    [Serializable]
    private struct QuestSaveData
    {
        public string selectedItemId;
        public int amount;
        public float totalValue;
    }

    public object save()
    {
        return new QuestSaveData
        {
            selectedItemId = selectedItem != null ? selectedItem.id : "",
            amount = this.amount,
            totalValue = this.totalValue
        };
    }

    public void load(object data)
    {
        var saveData = (QuestSaveData)data;
        Item matched = Array.Find(possibleItems, item => item != null && item.id == saveData.selectedItemId);

        if (matched != null)
        {
            selectedItem = matched;
            previousItem = matched;
            amount = saveData.amount;
            totalValue = saveData.totalValue;
            questLoadedFromSave = true;
            RefreshQuestProgress();
        }
    }
}