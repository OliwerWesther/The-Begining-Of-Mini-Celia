using TMPro;
using UnityEngine;

public class InventoryTooltip : MonoBehaviour
{
    public static InventoryTooltip Instance { get; private set; }

    [Header("Panel")]
    [SerializeField] private GameObject descriptionPanel;

    [Header("Text Fields")]
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI valueText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Hide();
    }

    public void Show(Item item)
    {
        if (item == null || descriptionPanel == null) return;

        if (nameText != null)
        {
            nameText.text = string.IsNullOrWhiteSpace(item.displayName) ? item.id : item.displayName;
        }

        if (descriptionText != null)
        {
            descriptionText.text = item.description;
        }

        if (valueText != null)
        {
            valueText.text = $"Value: {item.value}";
        }

        descriptionPanel.SetActive(true);
    }

    public void Hide()
    {
        if (descriptionPanel != null)
        {
            descriptionPanel.SetActive(false);
        }
    }
}