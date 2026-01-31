using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int damageToPlayer = 10; // Amount to subtract from Player
    private int currentHealth;

    [Header("Movement (AI)")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float chaseRange = 5f;
    private Transform player;

    [Header("Visual Feedback")]
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    // Physics Variables
    private Rigidbody2D rb;
    private bool isStunned = false;

    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) originalColor = spriteRenderer.color;

        rb = GetComponent<Rigidbody2D>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        transform.rotation = Quaternion.identity; // Prevent rolling

        if (player == null) return;
        if (isStunned) return; // Don't move if knocked back

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance < chaseRange)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        }
    }

    // --- KNOCKBACK (When Player hits Enemy) ---
    public void GetKnockback(Vector2 direction, float force)
    {
        isStunned = true;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(direction * force, ForceMode2D.Impulse);
        }
        Invoke("RecoverStun", 0.2f);
    }

    private void RecoverStun()
    {
        isStunned = false;
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    // --- ENEMY TAKING DAMAGE ---
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0) { currentHealth = 0; };
        Debug.Log($"{gameObject.name} took {damage} dmg. HP: {currentHealth}");

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
            Invoke("ResetColor", 0.2f);
        }

        if (currentHealth <= 0) Die();
    }

    void ResetColor()
    {
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
    }

    void Die()
    {
        Debug.Log("Enemy Died!");
        Destroy(gameObject);
    }

    // --- DEALING DAMAGE TO PLAYER (The Update) ---
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // 1. Find the Health Script (Mask_Logic) on the Player
            Mask_Logic playerHealth = collision.gameObject.GetComponent<Mask_Logic>();

            if (playerHealth != null)
            {
                // 2. Deal Damage
                Debug.Log($"<color=red>Enemy Hit Player! Dealing {damageToPlayer} damage.</color>");
                playerHealth.TakeDamage(damageToPlayer);

                // 3. Optional: Push Player Back slightly so they don't get stuck inside enemy
                // (We can add this later if you want)
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
    }
}