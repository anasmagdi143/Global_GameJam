using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int damageToPlayer = 10;
    private int currentHealth;

    [Header("Movement (AI)")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float chaseRange = 5f;
    private Transform player;

    [Header("Visual Feedback")]
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    // --- NEW VARIABLES FOR PHYSICS ---
    private Rigidbody2D rb;
    private bool isStunned = false;

    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) originalColor = spriteRenderer.color;

        // Get Rigidbody (Required for knockback)
        rb = GetComponent<Rigidbody2D>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        // Fix: Prevent enemy from rolling like a ball
        transform.rotation = Quaternion.identity;

        if (player == null) return;

        // NEW: Stop chasing if we are being knocked back
        if (isStunned) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance < chaseRange)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        }
    }

    // --- NEW KNOCKBACK FUNCTION ---
    public void GetKnockback(Vector2 direction, float force)
    {
        isStunned = true; // Disable AI

        // Reset velocity for a clean hit (Using linearVelocity for Unity 6+)
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(direction * force, ForceMode2D.Impulse);
        }

        // Recover after 0.2s
        Invoke("RecoverStun", 0.2f);
    }

    private void RecoverStun()
    {
        isStunned = false;
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    // --- COMBAT SECTION ---
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took {damage} dmg. HP: {currentHealth}");

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
            Invoke("ResetColor", 0.2f);
        }

        if (currentHealth <= 0) Die();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log($"<color=red>Enemy touched Player! Dealt {damageToPlayer} damage.</color>");
        }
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
    }
}