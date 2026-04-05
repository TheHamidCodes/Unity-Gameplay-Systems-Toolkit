using UnityEngine;

/// <summary>
/// Pause menu with Save and Continue buttons.
/// Press Escape to toggle pause.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private SaveManager saveManager;
    [SerializeField] private GameDemo gameDemo;
    [SerializeField] private GameUI gameUI;

    private bool isPaused;

    private void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    // No keyboard shortcut — pause is triggered only via UI button

    public void TogglePause()
    {
        isPaused = !isPaused;
        if (pausePanel != null) pausePanel.SetActive(isPaused);

        Time.timeScale = isPaused ? 0f : 1f;
        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;
    }

    /// <summary>Save game and show confirmation.</summary>
    public void SaveGame()
    {
        gameDemo.SaveCurrentGame();
        if (gameUI != null) gameUI.ShowSaveStatus("Game Saved!");
    }

    /// <summary>Resume game.</summary>
    public void Continue()
    {
        if (isPaused) TogglePause();
    }
}
