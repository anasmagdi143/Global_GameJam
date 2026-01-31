using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth = 50;
    public int damageToPlayer = 10;
    private int currentHealth;

    [Header("AI Settings")]
    public Transform player;        // Drag your player here
    public float chaseSpeed = 2.0f; // How fast it runs
    public float chaseRange = 5.0f; // How far it can see you

    [Header("Components")]
    private SpriteRenderer _renderer;

    void Start()
    {
        currentHealth = maxHealth;
        _renderer = GetComponent<SpriteRenderer>();

        // AUTOMATION: If you forgot to drag the player, find them by Tag
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        // 1. Safety Check: If player is dead or missing, stop logic
        if (player == null) return;

        // 2. Check Distance
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // 3. Chase Logic
        if (distanceToPlayer < chaseRange)
        {
            ChasePlayer();
        }
    }

    void ChasePlayer()
    {
        // Move towards the player's position
        // Vector2.MoveTowards(CurrentPosition, TargetPosition, Speed * Time)
        transform.position = Vector2.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);
    }

    // 4. DAMAGE PLAYER ON COLLISION
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Did we hit the player?
        Mask_Logic playerScript = collision.gameObject.GetComponent<Mask_Logic>();

        if (playerScript != null)
        {
            // Deal Damage
            playerScript.TakeDamage(damageToPlayer);

            // Optional: Knockback the player slightly so they don't get stuck inside the enemy
            // (We can add this later if you need it)
        }
    }

    // --- YOUR OLD HEALTH CODE BELOW ---
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        // Flash White
        if (_renderer != null) _renderer.color = Color.white;
        Invoke("ResetColor", 0.1f);

        if (currentHealth <= 0) Die();
    }

    void ResetColor()
    {
        if (_renderer != null) _renderer.color = Color.red;
    }

    void Die()
    {
        Destroy(gameObject);
    }

    // DEBUG: Draw the chase range in the Scene view so you can tune it
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
    }
}