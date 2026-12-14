using System;
using UnityEngine;

public class CoinHolder : MonoBehaviour, ISavable
{
    public event Action<float, float> OnCoinsChanged;

    [SerializeField] private float coins;
    [Range(10f, 100000f)] public float loan = 72037f;

    public float Coins
    {
        get => coins;
        set
        {
            if (Mathf.Approximately(coins, value)) return;
            float previous = coins;
            coins = value;
            OnCoinsChanged?.Invoke(previous, coins);
        }
    }

    public void AddCoins(float amount)
    {
        Coins += amount;
    }

    // --- ISavable Implementation ---
    [Serializable]
    private struct CoinSaveData
    {
        public float coins;
        public float loan;
    }

    public object save()
    {
        return new CoinSaveData
        {
            coins = this.coins,
            loan = this.loan
        };
    }

    public void load(object data)
    {
        var saveData = (CoinSaveData)data;
        this.loan = saveData.loan;
        float previous = this.coins;
        this.coins = saveData.coins;
        OnCoinsChanged?.Invoke(previous, this.coins);
    }
}