using UnityEngine;
using UnityEngine.Rendering;

public class InventoryUI : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] GameObject uiItemPrefab;

    [Header("References")]
    [SerializeField] Transform uiInventoryParent;

    [Header("State")]
    [SerializeField] SerializedDictionary<string, GameObject> inventoryUI = new();

    private void Start()
    {
        if (Inventory.Instance != null)
        {
            Inventory.Instance.RegisterUI(this);
        }
    }

    public void AddUIItem(string inventoryId, Item item)
    {
        var itemUI = Instantiate(uiItemPrefab).GetComponent<ItemUI>();
        itemUI.transform.SetParent(uiInventoryParent, false);

        inventoryUI.Add(inventoryId, itemUI.gameObject);

        itemUI.Initialize(inventoryId, item, Inventory.Instance.OnInventorySlotClicked);
    }

    public void RemoveUIItem(string inventoryId)
    {
        if (inventoryUI.TryGetValue(inventoryId, out GameObject itemUI))
        {
            inventoryUI.Remove(inventoryId);
            Destroy(itemUI);
        }
    }
}