using UnityEngine;

/// <summary>
/// Procedurally builds the demo scene at runtime:
/// - Large ground plane
/// - Random obstacles (boxes/pillars)
/// - Colored materials for visual clarity
/// Attach to any GameObject in the scene.
/// </summary>
public class SceneSetup : MonoBehaviour
{
    [Header("Ground")]
    [SerializeField] private float groundSize = 80f;
    [SerializeField] private Color groundColor = new Color(0.2f, 0.35f, 0.2f);

    [Header("Obstacles")]
    [SerializeField] private int obstacleCount = 20;
    [SerializeField] private Color obstacleColor = new Color(0.4f, 0.3f, 0.2f);

    [Header("Boundary Walls")]
    [SerializeField] private bool spawnWalls = true;
    [SerializeField] private Color wallColor = new Color(0.3f, 0.25f, 0.2f);

    private void Awake()
    {
        BuildGround();
        if (spawnWalls) BuildWalls();
        BuildObstacles();
    }

    private void Start()
    {
        // Ground is ready — nothing extra needed
    }

    private void BuildGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(groundSize * 0.1f, 1f, groundSize * 0.1f);
        ground.transform.position = Vector3.zero;
        SetColor(ground, groundColor);
    }

    private void BuildWalls()
    {
        float half = groundSize * 0.5f;
        float wallH = 3f;
        float wallT = 1f;

        SpawnWall(new Vector3(0, wallH * 0.5f, half),  new Vector3(groundSize, wallH, wallT));
        SpawnWall(new Vector3(0, wallH * 0.5f, -half), new Vector3(groundSize, wallH, wallT));
        SpawnWall(new Vector3(half, wallH * 0.5f, 0),  new Vector3(wallT, wallH, groundSize));
        SpawnWall(new Vector3(-half, wallH * 0.5f, 0), new Vector3(wallT, wallH, groundSize));
    }

    private void SpawnWall(Vector3 pos, Vector3 scale)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "Wall";
        wall.transform.position = pos;
        wall.transform.localScale = scale;
        SetColor(wall, wallColor);
    }

    private void BuildObstacles()
    {
        float half = groundSize * 0.5f - 5f;
        for (int i = 0; i < obstacleCount; i++)
        {
            float x = Random.Range(-half, half);
            float z = Random.Range(-half, half);

            if (Mathf.Abs(x) < 5f && Mathf.Abs(z) < 5f) continue;

            float w = Random.Range(1f, 3f);
            float h = Random.Range(1.5f, 5f);
            float d = Random.Range(1f, 3f);

            GameObject obs = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obs.name = "Obstacle";
            obs.transform.position = new Vector3(x, h * 0.5f, z);
            obs.transform.localScale = new Vector3(w, h, d);
            obs.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            SetColor(obs, obstacleColor);
        }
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
