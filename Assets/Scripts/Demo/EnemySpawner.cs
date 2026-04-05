using Systems.Pooling;
using UnityEngine;

/// <summary>
/// Keeps exactly maxActiveEnemies enemies alive at all times.
/// Spawns on ground surface using Raycast. Enemies auto-wander when player is far.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ObjectPool enemyPool;
    [SerializeField] private Transform player;

    [Header("Settings")]
    [SerializeField] private int maxActiveEnemies = 7;
    [SerializeField] private float spawnRadius = 20f;
    [SerializeField] private float minSpawnDistance = 8f;
    [SerializeField] private Color enemyColor = Color.red;

    private int activeCount;

    private void Start()
    {
        for (int i = 0; i < maxActiveEnemies; i++)
            SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        // Random position around player
        Vector2 circle = Random.insideUnitCircle.normalized
            * Random.Range(minSpawnDistance, spawnRadius);

        float baseX = player != null ? player.position.x : 0f;
        float baseZ = player != null ? player.position.z : 0f;
        Vector3 spawnPos = new Vector3(baseX + circle.x, 50f, baseZ + circle.y);

        // Raycast down to find exact ground surface
        if (Physics.Raycast(spawnPos, Vector3.down, out RaycastHit hit, 100f))
            spawnPos.y = hit.point.y + 0.1f;
        else
            spawnPos.y = 0.1f;

        GameObject obj = enemyPool.GetObject();
        obj.transform.position = spawnPos;

        // Red color
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        foreach (var r in renderers)
        {
            r.material = new Material(Shader.Find("Standard"));
            r.material.color = enemyColor;
        }

        // Set target
        EnemyAI ai = obj.GetComponent<EnemyAI>();
        if (ai != null && player != null)
            ai.SetTarget(player);

        // On death: return to pool and respawn
        HealthSystem hs = obj.GetComponent<HealthSystem>();
        if (hs != null)
        {
            hs.OnDeath.RemoveAllListeners();
            hs.OnDeath.AddListener(() =>
            {
                activeCount--;
                enemyPool.ReturnObject(obj);
                SpawnEnemy();
            });
        }

        activeCount++;
    }
}
