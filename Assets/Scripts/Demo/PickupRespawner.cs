using UnityEngine;

/// <summary>
/// Handles item pickup logic and triggers respawn + score update.
/// </summary>
public class PickupRespawner : MonoBehaviour
{
    private Item item;
    private ItemSpawner spawner;
    private float respawnDelay;
    private GameDemo gameDemo;

    public void Init(Item item, ItemSpawner spawner, float respawnDelay, GameDemo gameDemo)
    {
        this.item = item;
        this.spawner = spawner;
        this.respawnDelay = respawnDelay;
        this.gameDemo = gameDemo;
    }

    private void OnTriggerEnter(Collider other)
    {
        InventorySystem inv = other.GetComponent<InventorySystem>();
        if (inv == null) return;

        inv.AddItem(item);

        // Show weapon on player — search in parent hierarchy
        WeaponHolder wh = other.GetComponentInParent<WeaponHolder>();
        if (wh == null) wh = other.GetComponentInChildren<WeaponHolder>();
        if (wh != null)
            wh.ShowWeapon();
        else
            Debug.LogWarning("[PickupRespawner] WeaponHolder not found on player!");

        // Add score for picking up item
        if (gameDemo != null)
            gameDemo.OnItemPickedUp();

        gameObject.SetActive(false);
        spawner.RespawnAfterDelay(respawnDelay);
    }
}
