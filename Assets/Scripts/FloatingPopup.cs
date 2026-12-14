using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class FloatingPopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private float floatSpeed = 45f;
    [SerializeField] private float lifetime = 0.9f;

    private CanvasGroup canvasGroup;
    private float timer;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (label == null) label = GetComponent<TextMeshProUGUI>();
    }

    public void Setup(string text)
    {
        if (label != null) label.text = text;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        transform.position += Vector3.up * (floatSpeed * Time.deltaTime);
        canvasGroup.alpha = 1f - (timer / lifetime);

        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}