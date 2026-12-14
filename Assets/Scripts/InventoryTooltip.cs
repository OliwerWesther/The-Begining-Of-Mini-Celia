using TMPro;
using UnityEngine;

public class InventoryTooltip : MonoBehaviour
{
    public static InventoryTooltip Instance { get; private set; }

    [Header("Panel")]
    [SerializeField] private GameObject descriptionPanel;
    [SerializeField] private RectTransform panelRect;

    [Header("Cursor Follow")]
    [SerializeField] private Vector2 cursorOffset = new Vector2(18f, -18f);
    [SerializeField] private float screenEdgePadding = 12f;

    [Header("Text Fields")]
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI valueText;

    private Canvas rootCanvas;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (descriptionPanel != null && panelRect == null)
        {
            panelRect = descriptionPanel.GetComponent<RectTransform>();
        }
        rootCanvas = GetComponentInParent<Canvas>();

        Hide();
    }

    private void Update()
    {
        if (descriptionPanel != null && descriptionPanel.activeSelf)
        {
            FollowCursor();
        }
    }

    private void FollowCursor()
    {
        if (panelRect == null) return;

        float scaleFactor = rootCanvas != null ? rootCanvas.scaleFactor : 1f;
        Vector2 panelSize = panelRect.rect.size * scaleFactor;
        Vector2 pivot = panelRect.pivot;

        Vector2 targetPos = (Vector2)Input.mousePosition + cursorOffset;

        // Clamp inside screen bounds accounting for pivot and canvas scale
        float minX = screenEdgePadding + (panelSize.x * pivot.x);
        float maxX = Screen.width - screenEdgePadding - (panelSize.x * (1f - pivot.x));
        float minY = screenEdgePadding + (panelSize.y * pivot.y);
        float maxY = Screen.height - screenEdgePadding - (panelSize.y * (1f - pivot.y));

        targetPos.x = Mathf.Clamp(targetPos.x, minX, maxX);
        targetPos.y = Mathf.Clamp(targetPos.y, minY, maxY);

        panelRect.position = targetPos;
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
        FollowCursor(); // Snap immediately on open so there's no 1-frame jump
    }

    public void Hide()
    {
        if (descriptionPanel != null)
        {
            descriptionPanel.SetActive(false);
        }
    }
}