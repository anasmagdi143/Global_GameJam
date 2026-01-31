using UnityEngine;
using UnityEngine.UI;

public class PlayerStatsUI : MonoBehaviour
{
    [Header("References")]
    public Mask_Logic playerScript; // Drag your Player object here

    [Header("Heart Setup")]
    public GameObject heartContainer; // Drag the "HeartContainer" object here
    public GameObject heartPrefab;    // Drag the "HeartIcon" prefab here
    public int healthPerHeart = 2;    // Example: 10 Health / 2 = 5 Hearts

    [Header("Skull Setup")]
    public GameObject skullContainer; // Drag the "SkullContainer" object here
    public GameObject skullPrefab;    // Drag the "SkullIcon" prefab here
    public int sanityPerSkull = 10;   // Example: 50 Sanity / 10 = 5 Skulls

    // We use these to check if stats changed so we don't lag the game
    private int lastHealth = -1;
    private int lastSanity = -1;

    void Update()
    {
        if (playerScript == null) return;

        // 1. Check if Health changed
        if (playerScript.currentHealth != lastHealth)
        {
            UpdateHearts();
            lastHealth = playerScript.currentHealth;
        }

        // 2. Check if Sanity changed
        if (playerScript.currentSanity != lastSanity)
        {
            UpdateSkulls();
            lastSanity = playerScript.currentSanity;
        }
    }

    void UpdateHearts()
    {
        // Clear old hearts
        foreach (Transform child in heartContainer.transform)
        {
            Destroy(child.gameObject);
        }

        // Math: 10 Health / 2 = 5 Hearts
        // Mathf.Max(0, ...) ensures we don't crash if health is negative
        int heartCount = Mathf.Max(0, playerScript.currentHealth / healthPerHeart);

        // Create new hearts
        for (int i = 0; i < heartCount; i++)
        {
            Instantiate(heartPrefab, heartContainer.transform);
        }
    }

    void UpdateSkulls()
    {
        // Clear old skulls
        foreach (Transform child in skullContainer.transform)
        {
            Destroy(child.gameObject);
        }

        // Math: 50 Sanity / 10 = 5 Skulls
        int skullCount = Mathf.Max(0, playerScript.currentSanity / sanityPerSkull);

        // Create new skulls
        for (int i = 0; i < skullCount; i++)
        {
            Instantiate(skullPrefab, skullContainer.transform);
        }
    }
}