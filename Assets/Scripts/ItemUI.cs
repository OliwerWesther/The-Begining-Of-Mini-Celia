using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    [SerializeField] private Image image;
    [SerializeField] private Button button;

    private Item currentItem;

    public void Initialize(string inventoryId, Item item, Action<string> onDropClicked)
    {
        currentItem = item;

        if (item != null && image != null)
        {
            if (item.icon != null)
            {
                image.sprite = item.icon;
                image.color = Color.white;
                image.enabled = true;
            }
            else
            {
                image.enabled = false;
            }
        }

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                SoundManager.PlaySound(SoundType.ButtonClick);
                InventoryTooltip.Instance?.Hide();
                onDropClicked?.Invoke(inventoryId);
            });
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (currentItem != null)
        {
            SoundManager.PlaySound(SoundType.ButtonHover);
            InventoryTooltip.Instance?.Show(currentItem);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        InventoryTooltip.Instance?.Hide();
    }
}