using TMPro;
using UnityEngine;

public class Quest : MonoBehaviour
{
    public float totalValue;

    [Range(1, 5)] public int minAmount = 3;
    [Range(5, 10)] public int maxAmount = 7;
    public int amount;

    [Header("Quest Items")]
    public Item[] possibleItems; // Assign all your Item ScriptableObjects here in the Inspector
    private Item selectedItem; //The item randomly choosen for the quest.

    public TextMeshProUGUI textMeshProUGUI;

    private void Start()
    {
        GenerateQuest();
    }

    public void GenerateQuest()
    {
        //Pick a random Item from the array
        int randomItem = Random.Range(0, possibleItems.Length);
        selectedItem = possibleItems[randomItem];

        //Coin function
        amount = Random.Range(minAmount, maxAmount + 1);
        totalValue = selectedItem.value * amount;

        textMeshProUGUI.text = $"Obtain <b><color=#A80000>{amount}</color></b> amount of <u><color=#8E9297>{selectedItem.id}</color></u>\n\nThe <i><color=#00D118>reward</color></i> will be <b><color=#38BDF8>{totalValue}</color></b> Coins.";
    }
}