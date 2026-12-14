using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "RumbledCode/Item", order = 1)]
public class Item : ScriptableObject
{
    public string id;
    public string displayName; // Player-facing name (e.g., "Health Potion")
    [TextArea(2, 5)] public string description;
    public Sprite icon;
    //public GameObject prefab;
    [Range(1, 10)] public float value;
}