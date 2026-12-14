using TMPro;
using UnityEngine;

public class Quest : MonoBehaviour
{
    public float totalValue;

    [Range(1,5)]public int minAmount = 3;
    [Range(5,10)]public int maxAmount = 7;
    public int amount;

    public Item item;


    public TextMeshProUGUI textMeshProUGUI;

    private void Start()
    {
        amount = Random.Range(minAmount, maxAmount + 1);
        print(amount);
    }

    private void Update()
    {
        totalValue = item.value * amount;

        //textMeshProUGUI = "Obtain" + amount + item.id + "The reward will be" + totalValue + "Coins";
        textMeshProUGUI.text = $"Obtain {amount} {item.id}. The reward will be {totalValue} Coins";
        //Putting a $ right before the opening quote tells C# to evaluate anything inside curly braces {} as code and insert its value directly into the text.
    }
}
