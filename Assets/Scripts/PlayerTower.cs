using UnityEngine;
using UnityEngine.UI;

public class PlayerTower : MonoBehaviour
{
    public float maxHealth = 100;
    public float currentHealth;
    public Image healthBar;
    public GameManager gameManager; // Assign GameManager reference in Inspector

    public static PlayerTower instance; // Singleton instance

    private bool gameOverExecuted = false; // Flag to track if game over logic has been executed

    void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("More than one PlayerTower in scene!");
            return;
        }
        instance = this;
    }

    void Start()
    {
        currentHealth = maxHealth;
        PlayerStats.Lives = currentHealth; // Initialize PlayerStats lives
        UpdateHealthBar();
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth); // Ensure health doesn't go below 0
        PlayerStats.Lives = currentHealth; // Sync PlayerStats lives
        UpdateHealthBar();

        if (currentHealth <= 0 && !gameOverExecuted)
        {
            // Handle tower destruction or game over logic here
            Debug.Log("Player Tower Destroyed!");
            PlayerStats.Lives = 0;
            gameOverExecuted = true; // Set flag to true to prevent further execution

        }
    }

    public void UpdateHealthBar()
    {
        healthBar.fillAmount = (float)currentHealth / maxHealth;
    }

}
