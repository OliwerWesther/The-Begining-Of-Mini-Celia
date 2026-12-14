using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;


public class ItemInventoryDescription : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public TextMeshProUGUI descriptionText;
    Item item;

    public GameObject DescriptionPanel;

    private void Update()
    {
        descriptionText.text = $"{item.description}";
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        DescriptionPanel.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        DescriptionPanel.SetActive(false);
    }
}
