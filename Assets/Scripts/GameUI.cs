using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages all HUD elements: HP bar, inventory count, score, save status, and game-over panel.
/// </summary>
public class GameUI : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private HealthSystem healthSystem;
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TMP_Text healthText;

    [Header("Inventory")]
    [SerializeField] private InventorySystem inventorySystem;
    [SerializeField] private TMP_Text inventoryText;

    [Header("Score & Save")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text saveStatusText;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private GameDemo gameDemo;

    private void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (healthSystem != null)
        {
            healthSystem.OnDamaged.AddListener(UpdateHealth);
            healthSystem.OnDeath.AddListener(ShowGameOver);
            UpdateHealth(healthSystem.CurrentHealth, healthSystem.MaxHealth);
        }

        if (inventorySystem != null)
        {
            inventorySystem.OnItemAdded += _ => UpdateInventory();
            inventorySystem.OnItemRemoved += _ => UpdateInventory();
            UpdateInventory();
        }

    }

    private void UpdateHealth(float current, float max)
    {
        if (hpSlider != null) hpSlider.value = current / max;
        if (healthText != null) healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
    }

    private void UpdateInventory()
    {
        if (inventoryText != null)
            inventoryText.text = $"Items: {inventorySystem.GetItems().Count}";
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null) scoreText.text = $"Score: {score}";
    }

    public void ShowSaveStatus(string msg)
    {
        if (saveStatusText == null) return;
        saveStatusText.text = msg;
        CancelInvoke(nameof(ClearSaveStatus));
        Invoke(nameof(ClearSaveStatus), 2f);
    }

    private void ClearSaveStatus()
    {
        if (saveStatusText != null) saveStatusText.text = "";
    }

    private void ShowGameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void SetFinalScore(int score)
    {
        if (finalScoreText != null) finalScoreText.text = $"Final Score: {score}";
    }

    public void GoToMainMenu()
    {
        if (gameDemo != null) gameDemo.GoToMainMenu();
    }
}
