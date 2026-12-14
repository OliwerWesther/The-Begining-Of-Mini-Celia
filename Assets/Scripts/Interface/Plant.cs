using UnityEngine;

public class Plant : Interface
{
    [Header("Plant")]
    [SerializeField] public Inventory inventoryScript;

    private new void Awake()
    {
        inventoryScript = FindAnyObjectByType<Inventory>();
    }

    private void OnDisable()
    {
        ResetPlant();
    }

    public void ResetPlant()
    {
        timeHeld = 0f;
        inRange = false;
    }

    protected override void Update()
    {
        base.Update();

        if (inRange && timeHeld >= timeToHold)
        {
            inventoryScript.canPickup = true;
            inventoryScript.PickUp(gameObject);
        }
        else
        {
            inventoryScript.canPickup = false;
        }
    }
}