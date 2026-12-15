using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Settings : MonoBehaviour, IPointerClickHandler
{
    [Header("Keybinds")]
    public KeyCode upKey = KeyCode.W;
    public KeyCode leftKey = KeyCode.A;
    public KeyCode rightKey = KeyCode.D;
    public KeyCode downKey = KeyCode.S;
    public KeyCode interactKey = KeyCode.E;
    public KeyCode climbKey = KeyCode.Space;
    public KeyCode inventoryKey = KeyCode.I;

    [Header("Texts")]
    public TextMeshProUGUI upText;
    public TextMeshProUGUI leftText;
    public TextMeshProUGUI rightText;
    public TextMeshProUGUI downText;
    public TextMeshProUGUI interactText;
    public TextMeshProUGUI climbText;
    public TextMeshProUGUI inventoryText;

    [Header("Bools")]
    public bool test;

    public void OnPointerClick(PointerEventData eventData)
    {
        upText.text = "testing";
    }

    private void Update()
    {
        if (test)
        {
            upText.text = "testing";
        }
    }
}