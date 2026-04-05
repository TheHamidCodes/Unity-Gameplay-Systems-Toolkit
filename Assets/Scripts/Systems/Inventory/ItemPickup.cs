using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [SerializeField] private Item item;

    private void OnTriggerEnter(Collider other)
    {
        if (item == null)
        {
            Debug.LogWarning("ItemPickup: Item reference is null. Assign an Item in the Inspector.", this);
            return;
        }

        InventorySystem inventorySystem = other.GetComponent<InventorySystem>();
        if (inventorySystem == null) return;

        inventorySystem.AddItem(item);
        gameObject.SetActive(false);
    }
}
