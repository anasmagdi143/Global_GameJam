using UnityEngine;
using System.Collections;

public class PlayerCombat : MonoBehaviour
{
    [Header("Prototype Settings")]
    public Transform attackPoint;
    public float attackRange = 1.0f;
    public LayerMask enemyLayers;
    public float attackCooldown = 0.5f;

    [Header("Visual Feedback")]
    public SpriteRenderer myRenderer;
    public Color attackColor = Color.red;

    private Mask_Logic maskLogic;
    private float nextAttackTime = 0f;
    private Color originalColor;

    void Start()
    {
        maskLogic = GetComponent<Mask_Logic>();

        // Auto-find renderer
        if (myRenderer == null) myRenderer = GetComponent<SpriteRenderer>();
        if (myRenderer != null) originalColor = myRenderer.color;

        if (attackPoint == null) attackPoint = transform;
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
        // 1. VISUAL FEEDBACK (Color Flash Only)
        StartCoroutine(FlashAttackColor());

        // 2. DETECT ENEMIES
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        // 3. DAMAGE LOGIC
        foreach (Collider2D enemy in hitEnemies)
        {
            Enemy enemyScript = enemy.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                int damage = (maskLogic != null) ? maskLogic.currentAttack : 10;
                Debug.Log($" SWORD HIT {enemy.name} for {damage} damage!");
                enemyScript.TakeDamage(damage);
            }
        }
    }

    IEnumerator FlashAttackColor()
    {
        if (myRenderer != null)
        {
            myRenderer.color = attackColor;
            yield return new WaitForSeconds(0.1f);
            myRenderer.color = originalColor;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}