using UnityEngine;
using UnityEngine.UI;

public class HeartSystem : MonoBehaviour
{
    [Header("Connections")]
    public Mask_Logic player;       // Drag your Player here
    public GameObject heartPrefab;  // Drag the Heart Prefab here
    public Transform container;     // Drag the "HeartContainer" panel here

    private int lastHealthValue = -1; // To remember what health we had

    void Update()
    {
        // Optimization: Only redraw if health ACTUALLY changed
        if (player.currentHealth != lastHealthValue)
        {
            DrawHearts();
            lastHealthValue = player.currentHealth;
        }
    }

    void DrawHearts()
    {
        // 1. Clear existing hearts (Destroy old children)
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }

        // 2. Calculate how many hearts we need
        // Example: 15 Health / 5 = 3 Hearts.
        int heartCount = player.currentHealth / 5;

        // 3. Create the new hearts
        for (int i = 0; i < heartCount; i++)
        {
            Instantiate(heartPrefab, container);
        }
    }
}