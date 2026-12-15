using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Collider2D))]
public class Inventory : MonoBehaviour, ISavable
{
    public static Inventory Instance { get; private set; }

    public event Action OnInventoryChanged;

    [Header("Settings")]
    [SerializeField] private int maxSlots = 20;

    [Header("Item Database (Auto-populated in Editor)")]
    [SerializeField] private Item[] allItems;

    [Header("Live bools")]
    [SerializeField] public bool canPickup;

    [Header("Drop Location")]
    [SerializeField] Vector3 dropLocation = new Vector3(0, -1, 0);

    [Header("Prefabs")]
    [SerializeField] GameObject droppedItemPrefab;

    [Header("Open Inventory")]
    public KeyCode inventoryButton = KeyCode.I;
    public GameObject inventoryCanvas;
    public bool isOpen = false;

    [Header("State")]
    [SerializeField] SerializedDictionary<string, Item> inventory = new();

    private InventoryUI ui;
    private readonly List<GameObject> runtimeDroppedItems = new List<GameObject>();

#if UNITY_EDITOR
    private void OnValidate()
    {
        string[] guids = UnityEditor.AssetDatabase.FindAssets("t:Item");
        allItems = new Item[guids.Length];
        for (int i = 0; i < guids.Length; i++)
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[i]);
            allItems[i] = UnityEditor.AssetDatabase.LoadAssetAtPath<Item>(path);
        }
    }
#endif

    private void Awake()
    {
        Instance = this;
        if (inventoryCanvas != null)
        {
            inventoryCanvas.SetActive(isOpen);
        }
    }

    private void Update()
    {
        if (Input.GetKeyUp(inventoryButton))
        {
            isOpen = !isOpen;
            inventoryCanvas.SetActive(isOpen);

            if (!isOpen)
            {
                InventoryTooltip.Instance?.Hide();
            }
        }
    }

    public void RegisterUI(InventoryUI newUI)
    {
        ui = newUI;
        foreach (var kvp in inventory)
        {
            ui.AddUIItem(kvp.Key, kvp.Value);
        }
        OnInventoryChanged?.Invoke();
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        PickUp(other.gameObject);
    }

    public void PickUp(GameObject other)
    {
        if (!other.CompareTag("DroppedItem")) return;

        var droppedItem = other.GetComponent<DroppedItem>()
                          ?? other.GetComponentInParent<DroppedItem>()
                          ?? other.GetComponentInChildren<DroppedItem>();
        if (droppedItem == null) return;

        var plantComponent = other.GetComponent<Plant>()
                             ?? other.GetComponentInParent<Plant>()
                             ?? other.GetComponentInChildren<Plant>();

        if (canPickup || plantComponent == null)
        {
            if (droppedItem.pickedUp || !droppedItem.CanBePickedUp) return;

            droppedItem.pickedUp = true;

            if (AddItem(droppedItem.item))
            {
                canPickup = false;

                SoundManager.PlaySound(SoundType.ItemPickup);

                var worldPlant = other.GetComponent<WorldPlant>()
                                 ?? other.GetComponentInParent<WorldPlant>()
                                 ?? other.GetComponentInChildren<WorldPlant>();

                if (worldPlant != null)
                {
                    if (WorldPlantManager.Instance != null)
                    {
                        WorldPlantManager.Instance.MarkPlantCollected(worldPlant.PlantId);
                    }
                    else
                    {
                        Debug.LogError("[Inventory] WorldPlantManager.Instance is NULL!");
                    }

                    worldPlant.gameObject.SetActive(false);
                }
                else
                {
                    runtimeDroppedItems.Remove(droppedItem.gameObject);

                    var col = droppedItem.GetComponent<Collider2D>();
                    if (col != null) col.enabled = false;
                    Destroy(droppedItem.gameObject);
                }
            }
            else
            {
                droppedItem.pickedUp = false;
            }
        }
    }

    public bool AddItem(Item item)
    {
        if (item == null) return false;
        if (inventory.Count >= maxSlots) return false;

        var inventoryId = Guid.NewGuid().ToString();
        inventory.Add(inventoryId, item);
        if (ui != null) ui.AddUIItem(inventoryId, item);

        OnInventoryChanged?.Invoke();
        return true;
    }

    public void OnInventorySlotClicked(string inventoryId)
    {
        if (CookingStation.ActiveStation != null && CookingStation.ActiveStation.IsOpen)
        {
            if (inventory.TryGetValue(inventoryId, out var item))
            {
                CookingStation.ActiveStation.TryAddIngredientFromInventory(inventoryId, item);
            }
            return;
        }

        DropItem(inventoryId);
    }

    public bool RemoveItemById(string inventoryId)
    {
        if (!inventory.Remove(inventoryId)) return false;
        if (ui != null) ui.RemoveUIItem(inventoryId);
        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool TryTakeOneItem(Item targetItem, out string takenInventoryId)
    {
        takenInventoryId = null;
        if (targetItem == null) return false;

        foreach (var kvp in inventory)
        {
            if (kvp.Value == targetItem)
            {
                takenInventoryId = kvp.Key;
                RemoveItemById(takenInventoryId);
                return true;
            }
        }
        return false;
    }

    public void DropItem(string inventoryId)
    {
        if (!inventory.TryGetValue(inventoryId, out var item)) return;

        inventory.Remove(inventoryId);
        if (ui != null) ui.RemoveUIItem(inventoryId);

        Vector3 spawnPos = transform.position + dropLocation;
        spawnPos.z = 0f;

        var droppedItemObj = Instantiate(droppedItemPrefab, spawnPos, Quaternion.identity);
        runtimeDroppedItems.Add(droppedItemObj);

        var droppedItem = droppedItemObj.GetComponent<DroppedItem>();
        if (droppedItem != null)
        {
            droppedItem.Initialize(item);
        }

        SoundManager.PlaySound(SoundType.ItemDrop);

        OnInventoryChanged?.Invoke();
    }

    public int GetItemCount(Item targetItem)
    {
        if (targetItem == null) return 0;

        int count = 0;
        foreach (var kvp in inventory)
        {
            if (kvp.Value == targetItem)
            {
                count++;
            }
        }
        return count;
    }

    public bool ConsumeItems(Item targetItem, int amountToRemove)
    {
        if (GetItemCount(targetItem) < amountToRemove) return false;

        List<string> keysToRemove = new List<string>();
        foreach (var kvp in inventory)
        {
            if (kvp.Value == targetItem)
            {
                keysToRemove.Add(kvp.Key);
                if (keysToRemove.Count == amountToRemove) break;
            }
        }

        foreach (string id in keysToRemove)
        {
            inventory.Remove(id);
            if (ui != null) ui.RemoveUIItem(id);
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    private string GetItemSaveKey(Item item)
    {
        if (item == null) return "";
        return !string.IsNullOrWhiteSpace(item.id) ? item.id : item.name;
    }

    private void ClearRuntimeDroppedItems()
    {
        for (int i = runtimeDroppedItems.Count - 1; i >= 0; i--)
        {
            if (runtimeDroppedItems[i] != null)
            {
                Destroy(runtimeDroppedItems[i]);
            }
        }
        runtimeDroppedItems.Clear();
    }

    // --- ISavable Implementation ---
    [Serializable]
    private struct InventorySaveData
    {
        public List<string> itemIds;
    }

    public object save()
    {
        List<string> ids = new List<string>();
        foreach (var kvp in inventory)
        {
            if (kvp.Value != null)
            {
                ids.Add(GetItemSaveKey(kvp.Value));
            }
        }
        return new InventorySaveData { itemIds = ids };
    }

    public void load(object data)
    {
        var saveData = (InventorySaveData)data;

        ClearRuntimeDroppedItems();

        if (ui != null)
        {
            foreach (var key in new List<string>(inventory.Keys))
            {
                ui.RemoveUIItem(key);
            }
        }
        inventory.Clear();

        if (saveData.itemIds == null)
        {
            OnInventoryChanged?.Invoke();
            return;
        }

        foreach (string savedId in saveData.itemIds)
        {
            if (string.IsNullOrEmpty(savedId)) continue;

            Item matchedItem = Array.Find(allItems, item => item != null && GetItemSaveKey(item) == savedId);
            if (matchedItem != null)
            {
                AddItem(matchedItem);
            }
            else
            {
                Debug.LogWarning($"Could not find Item matching saved ID: '{savedId}'");
            }
        }

        OnInventoryChanged?.Invoke();
    }
}