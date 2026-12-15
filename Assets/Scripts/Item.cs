using UnityEngine;[Tooltip("")]

[CreateAssetMenu(fileName = "Item", menuName = "RumbledCode/Item", order = 1)]
public class Item : ScriptableObject
{
    [Tooltip("The group of item it is, Example: Fruit, vegibles or hardware.")]
    public string id;
    [Tooltip("The name of the item.")]
    public string displayName; // Player-facing name (e.g., "Health Potion")
    [Tooltip("The description of the item.")]
    [TextArea(2, 5)] public string description;
    [Tooltip("The inventory symbol for the item.")]
    public Sprite icon;
    //public GameObject prefab;
    [Tooltip("The value in coins the item has.")]
    [Range(1, 10)] public float value;
}