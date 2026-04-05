using UnityEngine;

/// <summary>
/// Spawns item pickup spheres randomly across the map.
/// When picked up, respawns at a new random location after a delay.
/// </summary>
public class ItemSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Item item;
    [SerializeField] private GameObject itemPrefab; // assign sword prefab
    [SerializeField] private GameDemo gameDemo;

    [Header("Settings")]
    [SerializeField] private int itemCount = 5;
    [SerializeField] private float spawnRadius = 30f;
    [SerializeField] private float respawnDelay = 5f;
    [SerializeField] private Color itemColor = new Color(1f, 0.8f, 0f); // gold

    private void Start()
    {
        for (int i = 0; i < itemCount; i++)
            SpawnItem();
    }

    private void SpawnItem()
    {
        // Random position on ground
        Vector2 circle = Random.insideUnitCircle * spawnRadius;
        Vector3 pos = new Vector3(circle.x, 50f, circle.y);

        if (Physics.Raycast(pos, Vector3.down, out RaycastHit hit, 100f))
            pos.y = hit.point.y + 0.5f;
        else
            pos.y = 0.5f;

        // Build sword shape (same as WeaponHolder)
        GameObject obj = new GameObject("ItemPickup");
        obj.transform.position = pos;

        // Blade
        GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
        blade.transform.SetParent(obj.transform);
        blade.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        blade.transform.localScale = new Vector3(0.08f, 0.7f, 0.08f);
        SetColor(blade, new Color(1f, 0.85f, 0f));
        blade.GetComponent<Collider>().enabled = false;

        // Handle
        GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        handle.transform.SetParent(obj.transform);
        handle.transform.localPosition = new Vector3(0f, -0.1f, 0f);
        handle.transform.localScale = new Vector3(0.06f, 0.25f, 0.06f);
        SetColor(handle, new Color(0.4f, 0.2f, 0f));
        handle.GetComponent<Collider>().enabled = false;

        // Guard
        GameObject guard = GameObject.CreatePrimitive(PrimitiveType.Cube);
        guard.transform.SetParent(obj.transform);
        guard.transform.localPosition = new Vector3(0f, 0.1f, 0f);
        guard.transform.localScale = new Vector3(0.3f, 0.06f, 0.06f);
        SetColor(guard, new Color(0.6f, 0.4f, 0f));
        guard.GetComponent<Collider>().enabled = false;

        // Trigger collider
        SphereCollider trigger = obj.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 0.8f;

        // Remove any existing ItemPickup to avoid conflict with PickupRespawner
        ItemPickup existing = obj.GetComponentInChildren<ItemPickup>();
        if (existing != null) Destroy(existing);

        // Add pickup respawner
        PickupRespawner respawner = obj.AddComponent<PickupRespawner>();
        respawner.Init(item, this, respawnDelay, gameDemo);
    }

    public void RespawnAfterDelay(float delay)
    {
        Invoke(nameof(SpawnItem), delay);
    }

    private void SetColor(GameObject obj, Color color)
    {
        Renderer r = obj.GetComponent<Renderer>();
        if (r == null) return;
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        r.material = mat;
    }
}
