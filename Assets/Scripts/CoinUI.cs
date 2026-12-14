using System.Collections;
using TMPro;
using UnityEngine;

public class CoinUI : MonoBehaviour
{
    [Header("References")]
    public CoinHolder coinholder;
    public TextMeshProUGUI textMeshPro;

    [Header("Animation & Popup")]
    [SerializeField] private float rollDuration = 0.45f;
    [SerializeField] private FloatingPopup popupPrefab;
    [SerializeField] private Transform popupSpawnPoint;

    private float displayedCoins;
    private Coroutine rollRoutine;

    private void Start()
    {
        if (coinholder != null)
        {
            displayedCoins = coinholder.Coins;
            coinholder.OnCoinsChanged += HandleCoinsChanged;
        }
        UpdateText(displayedCoins);
    }

    private void OnDestroy()
    {
        if (coinholder != null)
        {
            coinholder.OnCoinsChanged -= HandleCoinsChanged;
        }
    }

    private void HandleCoinsChanged(float oldAmount, float newAmount)
    {
        float delta = newAmount - oldAmount;

        if (delta > 0f && popupPrefab != null)
        {
            Transform parent = popupSpawnPoint != null ? popupSpawnPoint : transform;
            FloatingPopup popup = Instantiate(popupPrefab, parent.position, Quaternion.identity, parent);
            popup.Setup($"+{Mathf.RoundToInt(delta)}");
        }

        if (rollRoutine != null) StopCoroutine(rollRoutine);
        rollRoutine = StartCoroutine(RollCoinsRoutine(displayedCoins, newAmount));
    }

    private IEnumerator RollCoinsRoutine(float startValue, float targetValue)
    {
        float elapsed = 0f;
        while (elapsed < rollDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / rollDuration);
            displayedCoins = Mathf.Lerp(startValue, targetValue, t);
            UpdateText(displayedCoins);
            yield return null;
        }

        displayedCoins = targetValue;
        UpdateText(displayedCoins);
    }

    private void UpdateText(float value)
    {
        float targetLoan = coinholder != null ? coinholder.loan : 0f;
        textMeshPro.text = $"{Mathf.RoundToInt(value)} / {Mathf.RoundToInt(targetLoan)}";
    }

    public void AddOneCoin() => coinholder.AddCoins(1f);
    public void AddTenCoins() => coinholder.AddCoins(10f);
    public void AddHundredCoins() => coinholder.AddCoins(100f);
    public void AddFullLoan() => coinholder.Coins = coinholder.loan;
}