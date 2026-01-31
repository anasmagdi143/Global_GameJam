using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Needed to reload the level

public class PlayerStatsUI : MonoBehaviour
{
    [Header("References")]
    public Mask_Logic playerScript;

    [Header("Game Over Setup")]
    public GameObject gameOverScreen; // Drag your Game Over Image here

    [Header("Heart Setup")]
    public GameObject heartContainer;
    public GameObject heartPrefab;
    public int healthPerHeart = 10;

    [Header("Skull Setup")]
    public GameObject skullContainer;
    public GameObject skullPrefab;
    public int sanityPerSkull = 10;

    private int lastHealth = -1;
    private int lastSanity = -1;

    void Start()
    {
        // Ensure Game Over screen is hidden when game starts
        if (gameOverScreen != null) gameOverScreen.SetActive(false);
    }

    void Update()
    {
        // --- DEATH LOGIC ---
        if (playerScript == null)
        {
            HandleDeath();
            return;
        }

        // --- NORMAL GAMEPLAY LOGIC ---
        if (playerScript.currentHealth != lastHealth)
        {
            UpdateHearts(playerScript.currentHealth);
            lastHealth = playerScript.currentHealth;
        }

        if (playerScript.currentSanity != lastSanity)
        {
            UpdateSkulls(playerScript.currentSanity);
            lastSanity = playerScript.currentSanity;
        }
    }

    void HandleDeath()
    {
        // 1. Clear the UI icons
        if (heartContainer.transform.childCount > 0) UpdateHearts(0);
        if (skullContainer.transform.childCount > 0) UpdateSkulls(0);

        // 2. Show the Game Over Screen
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);
        }

        // 3. Restart Level on Click or 'R' Key
        if (Input.GetKeyDown(KeyCode.R) || Input.GetMouseButtonDown(0))
        {
            // Reloads the currently active scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void UpdateHearts(int currentVal)
    {
        foreach (Transform child in heartContainer.transform) Destroy(child.gameObject);
        if (currentVal <= 0) return;
        int heartCount = Mathf.CeilToInt((float)currentVal / healthPerHeart);
        for (int i = 0; i < heartCount; i++) Instantiate(heartPrefab, heartContainer.transform);
    }

    void UpdateSkulls(int currentVal)
    {
        foreach (Transform child in skullContainer.transform) Destroy(child.gameObject);
        if (currentVal <= 0) return;
        int skullCount = Mathf.CeilToInt((float)currentVal / sanityPerSkull);
        for (int i = 0; i < skullCount; i++) Instantiate(skullPrefab, skullContainer.transform);
    }
}