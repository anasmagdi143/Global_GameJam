using UnityEngine;
using System.Collections;

public class PlayerCombat : MonoBehaviour
{
    [Header("Prototype Settings")]
    public Transform attackPoint;   // Where the slash happens
    public float attackRange = 1.0f;
    public LayerMask enemyLayers;   // Essential: What are we hitting?
    public float attackCooldown = 0.5f;

    [Header("Visual Feedback (For Cube Testing)")]
    public SpriteRenderer myRenderer; // Assign your cube's renderer here
    public Color attackColor = Color.red; // Flashes red when attacking

    private Mask_Logic maskLogic;
    private Animator animator;
    private float nextAttackTime = 0f;
    private Color originalColor;

    void Start()
    {
        // 1. Safe Component Getting
        maskLogic = GetComponent<Mask_Logic>();
        animator = GetComponent<Animator>();

        // If we didn't drag the renderer manually, try to find it
        if (myRenderer == null) myRenderer = GetComponent<SpriteRenderer>();
        if (myRenderer != null) originalColor = myRenderer.color;

        // SAFEGUARD: If you forgot to create an AttackPoint, use the player's own position
        if (attackPoint == null)
        {
            Debug.LogWarning("?? No AttackPoint assigned! Using Player position as default.");
            attackPoint = transform;
        }
    }

    void Update()
    {
        if (Time.time >= nextAttackTime)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Attack();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }

    void Attack()
    {
        // 1. VISUAL FEEDBACK (The "No Animation" Fix)
        // Since we have no animation, we flash the cube color
        StartCoroutine(FlashAttackColor());

        // 2. ANIMATION (Exception Handled)
        // If animator is missing, we just skip this line. No error.
        if (animator != null)
        {
            animator.SetTrigger("Slash");
        }

        // 3. DETECT ENEMIES
        // We use the safe 'attackPoint' (which defaults to self if missing)
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        if (hitEnemies.Length == 0)
        {
            Debug.Log("Swung sword! (Hit nothing)");
        }

        // 4. DAMAGE LOGIC
        foreach (Collider2D enemy in hitEnemies)
        {
            Enemy enemyScript = enemy.GetComponent<Enemy>();

            // CRITICAL CHECK: Does the thing we hit actually have an Enemy script?
            if (enemyScript != null)
            {
                int damage = (maskLogic != null) ? maskLogic.currentAttack : 10; // Default to 10 if mask logic fails
                enemyScript.TakeDamage(damage);
                Debug.Log($"?? Hit {enemy.name} for {damage} damage!");
            }
        }
    }

    // A quick coroutine to flash the color so you see you pressed the button
    IEnumerator FlashAttackColor()
    {
        if (myRenderer != null)
        {
            myRenderer.color = attackColor;
            yield return new WaitForSeconds(0.1f);
            myRenderer.color = originalColor;
        }
    }

    // DRAW THE HITBOX (So you can see it in the Scene View)
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}