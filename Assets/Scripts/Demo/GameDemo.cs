using Systems.Pooling;
using UnityEngine;

/// <summary>
/// Central game manager for the demo scene.
/// Wires all systems together and manages score + save/load.
///
/// Keyboard controls (Play Mode):
///   WASD / Arrow Keys  - Move player
///   H                  - Heal player (20 HP)
///   S                  - Save game
///   L                  - Load game
///   R                  - Restart (reload scene)
/// </summary>
public class GameDemo : MonoBehaviour
{
    [Header("Systems")]
    [SerializeField] private HealthSystem playerHealth;
    [SerializeField] private InventorySystem inventorySystem;
    [SerializeField] private SaveManager saveManager;
    [SerializeField] private EnemySpawner enemySpawner;

    [Header("UI")]
    [SerializeField] private GameUI gameUI;

    private int score;
    private bool gameOver;

    private void Start()
    {
        // Load saved score if exists
        GameData data = saveManager.LoadGame();
        score = data.Score;
        gameUI.UpdateScore(score);
        gameUI.ShowSaveStatus(data.Score > 0 ? $"Welcome back! Score: {data.Score}" : "New game started");

        // Wire save events to UI
        saveManager.OnSaved.AddListener(() => gameUI.ShowSaveStatus("Game Saved!"));
        saveManager.OnSaveDeleted.AddListener(() => gameUI.ShowSaveStatus("Save Deleted"));

        // Wire player death
        playerHealth.OnDeath.AddListener(OnPlayerDeath);

        // Wire inventory pickup feedback
        inventorySystem.OnItemAdded += item =>
            gameUI.ShowSaveStatus($"Picked up: {item.itemName}");

        Debug.Log("[GameDemo] Demo started. WASD to move, H to heal, S to save, L to load.");
    }

    private void Update()
    {
        if (gameOver) return;

        if (Input.GetKeyDown(KeyCode.L))
        {
            GameData data = saveManager.LoadGame();
            score = data.Score;
            gameUI.UpdateScore(score);
            gameUI.ShowSaveStatus($"Loaded — Score: {score}");
        }

        if (Input.GetKeyDown(KeyCode.R))
            RestartGame();
    }

    /// <summary>Save current game state — called from PauseMenu.</summary>
    public void SaveCurrentGame()
    {
        saveManager.SaveGame(new GameData { Level = 1, Score = score });
    }

    /// <summary>Call this when an enemy is killed.</summary>
    public void OnEnemyKilled()
    {
        score += 10;
        gameUI.UpdateScore(score);
    }

    /// <summary>Call this when an item is picked up.</summary>
    public void OnItemPickedUp()
    {
        score += 5;
        gameUI.UpdateScore(score);
        gameUI.ShowSaveStatus("+5 Item picked up!");
    }

    private void OnPlayerDeath()
    {
        gameOver = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        gameUI.SetFinalScore(score);
        Debug.Log($"[GameDemo] Game Over. Final score: {score}");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
