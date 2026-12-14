using TMPro;
using UnityEngine;

public class CoinUI : MonoBehaviour
{
    public CoinHolder coinholder;
    [Range(10f, 100000f)] public float loan = 72037f;
    public TextMeshProUGUI textMeshPro;

    // Update is called once per frame
    void Update()
    {
        textMeshPro.text = coinholder.coins + " / " + loan;
    }

    public void AddOneCoin()
    {
        coinholder.coins += 1f;
    }
    public void AddTenCoins()
    {
        coinholder.coins += 10f;
    }
    public void AddHundredCoins()
    {
        coinholder.coins += 100f;
    }
    public void AddFullLoan()
    {
        coinholder.coins = loan;
    }
}


