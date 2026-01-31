using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHealth = 50;
    private int currentHealth;
    private SpriteRenderer _renderer;

    void Start()
    {
        currentHealth = maxHealth;
        _renderer = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took {damage} dmg. HP: {currentHealth}");

        // Simple feedback: Flash White when hit
        if (_renderer != null) _renderer.color = Color.white;
        Invoke("ResetColor", 0.1f);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void ResetColor()
    {
        if (_renderer != null) _renderer.color = Color.red; // Assuming enemies are red
    }

    void Die()
    {
        Debug.Log("Enemy destroyed!");
        Destroy(gameObject);
    }
}