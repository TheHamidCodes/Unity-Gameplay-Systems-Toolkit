using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Main Menu controller.
/// Attach to a GameObject in the MainMenu scene.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "GameScene";
    [SerializeField] private SaveManager saveManager;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
    }

    /// <summary>Start a fresh new game (deletes existing save).</summary>
    public void StartNewGame()
    {
        if (saveManager != null)
            saveManager.DeleteSave();
        SceneManager.LoadScene(gameSceneName);
    }

    /// <summary>Continue from saved game.</summary>
    public void LoadGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    /// <summary>Check if a save file exists to enable/disable Load button.</summary>
    public bool HasSave()
    {
        if (saveManager == null) return false;
        GameData data = saveManager.LoadGame();
        return data.Score > 0 || data.Level > 1;
    }
}
