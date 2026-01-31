using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D body;
    private Animator anim;
    private BoxCollider2D boxCollider;
    private Mask_Logic maskLogic; // 1. Reference to the Mask Logic script

    [Header("Movement Settings")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpPower = 10f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Combat Settings")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private LayerMask enemyLayers;
    // We keep this as a "Backup" in case Mask_Logic is missing
    [SerializeField] private int defaultDamage = 10;
    [SerializeField] private float knockbackForce = 10f;

    private Vector3 originalScale;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();

        // 2. CRASH FIX: Look for Animator in the CHILD object (Visuals)
        anim = GetComponentInChildren<Animator>();
        if (anim == null) Debug.LogWarning("⚠️ No Animator found in children! Check your Visuals object.");

        // 3. GET MASK LOGIC
        maskLogic = GetComponent<Mask_Logic>();

        originalScale = transform.localScale;
    }

    private void Update()
    {
        // 1. MOVEMENT (Use Mask Speed if available, otherwise default)
        // Check if we have a mask, if yes use its speed, else use default 'speed'
        float currentSpeed = (maskLogic != null) ? maskLogic.currentSpeed : speed;

        float horizontalInput = Input.GetAxis("Horizontal");

        // Unity 6+ uses linearVelocity (use .velocity for older versions)
        body.linearVelocity = new Vector2(horizontalInput * currentSpeed, body.linearVelocity.y);

        // 2. FLIP CHARACTER
        if (horizontalInput > 0.01f)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);

        // 3. JUMP
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded())
            Jump();

        // 4. ATTACK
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
        if (anim != null) anim.SetTrigger("attack");

        Vector3 point = (attackPoint == null) ? transform.position : attackPoint.position;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(point, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log($"We hit {enemy.name}");
            Enemy enemyScript = enemy.GetComponent<Enemy>();

            if (enemyScript != null)
            {
                // 4. DYNAMIC DAMAGE CALCULATION
                // "If maskLogic exists, use its Attack. Otherwise, use default 10."
                int finalDamage = (maskLogic != null) ? maskLogic.currentAttack : defaultDamage;

                Debug.Log($"Dealing {finalDamage} Damage (Source: {(maskLogic != null ? "Mask" : "Default")})");

                // Deal Damage
                enemyScript.TakeDamage(finalDamage);

                // Apply Knockback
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