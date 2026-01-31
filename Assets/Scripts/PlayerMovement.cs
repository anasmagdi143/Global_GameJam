using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D body;
    private Animator anim;
    private BoxCollider2D boxCollider;

    [Header("Movement Settings")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpPower = 10f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Combat Settings")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private LayerMask enemyLayers;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float knockbackForce = 10f; // <--- NEW SETTING

    private Vector3 originalScale;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        if (anim == null) Debug.LogWarning("⚠️ No Animator found on this object!");

        boxCollider = GetComponent<BoxCollider2D>();
        originalScale = transform.localScale;
    }

    private void Update()
    {
        // 1. MOVEMENT
        float horizontalInput = Input.GetAxis("Horizontal");

        // Unity 6+ uses linearVelocity
        body.linearVelocity = new Vector2(horizontalInput * speed, body.linearVelocity.y);

        // 2. FLIP CHARACTER
        if (horizontalInput > 0.01f)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);

        // 3. JUMP
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded())
            Jump();

        // 4. ATTACK (Left Click)
        if (Input.GetMouseButtonDown(0))
        {
            Attack();
        }

        // 5. ANIMATOR
        if (anim != null)
        {
            anim.SetBool("run", horizontalInput != 0);
            anim.SetBool("grounded", isGrounded());
        }
    }

    private void Attack()
    {
        // A. Trigger Animation
        if (anim != null) anim.SetTrigger("attack");

        // B. Detect Enemies
        Vector3 point = (attackPoint == null) ? transform.position : attackPoint.position;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(point, attackRange, enemyLayers);

        // C. Deal Damage & Apply Knockback
        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log($"We hit {enemy.name}");
            Enemy enemyScript = enemy.GetComponent<Enemy>();

            if (enemyScript != null)
            {
                // 1. Damage
                enemyScript.TakeDamage(attackDamage);

                // 2. Knockback (NEW)
                // Calculate direction: from Player -> Enemy
                Vector2 direction = (enemy.transform.position - transform.position).normalized;
                enemyScript.GetKnockback(direction, knockbackForce);
            }
        }
    }

    private void Jump()
    {
        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpPower);
        if (anim != null) anim.SetTrigger("jump");
    }

    private bool isGrounded()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.25f, groundLayer);
        return raycastHit.collider != null;
    }

    private void OnDrawGizmos()
    {
        if (boxCollider != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(boxCollider.bounds.center + Vector3.down * 0.1f, boxCollider.bounds.size);
        }

        if (attackPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }
    }
}