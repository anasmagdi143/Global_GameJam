using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D body;
    private Animator anim;
    private BoxCollider2D boxCollider;
    private Mask_Logic maskLogic;

    [Header("Movement Settings")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpPower = 12f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Jump Feel")]
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;
    private float defaultGravity;

    [Header("Combat Settings")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private LayerMask enemyLayers;
    [SerializeField] private int defaultDamage = 10;
    [SerializeField] private float knockbackForce = 10f;

    // --- NEW: AUDIO SETTINGS ---
    [Header("Audio Settings")]
    [SerializeField] private AudioSource footstepAudioSource; // Drag "footsteps" object here
    [SerializeField] private AudioSource attackAudioSource;   // Drag "swordslash" object here
    // ---------------------------

    // --- COOLDOWN VARIABLES ---
    [SerializeField] private float attackCooldown = 0.4f;
    private float lastAttackTime = -1f;

    private Vector3 originalScale;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        anim = GetComponentInChildren<Animator>();
        if (anim == null) Debug.LogWarning("⚠️ No Animator found!");

        maskLogic = GetComponent<Mask_Logic>();
        originalScale = transform.localScale;
        defaultGravity = body.gravityScale;
    }

    private void Update()
    {
        // 1. MOVEMENT
        float currentSpeed = (maskLogic != null) ? maskLogic.currentSpeed : speed;
        float horizontalInput = Input.GetAxis("Horizontal");

        body.linearVelocity = new Vector2(horizontalInput * currentSpeed, body.linearVelocity.y);

        // 2. FLIP CHARACTER
        if (horizontalInput > 0.01f)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);

        // --- AUDIO LOGIC: FOOTSTEPS ---
        // Play sound IF: We are moving horizontally AND we are on the ground
        if (horizontalInput != 0 && isGrounded())
        {
            if (footstepAudioSource != null && !footstepAudioSource.isPlaying)
            {
                footstepAudioSource.Play();
            }
        }
        else
        {
            // Stop sound if we stop moving or jump
            if (footstepAudioSource != null && footstepAudioSource.isPlaying)
            {
                footstepAudioSource.Stop();
            }
        }
        // ------------------------------

        // 3. JUMP INPUT
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded())
            Jump();

        // 4. BETTER JUMP PHYSICS
        if (body.linearVelocity.y < 0)
        {
            body.gravityScale = defaultGravity * fallMultiplier;
        }
        else if (body.linearVelocity.y > 0 && !Input.GetKey(KeyCode.Space))
        {
            body.gravityScale = defaultGravity * lowJumpMultiplier;
        }
        else
        {
            body.gravityScale = defaultGravity;
        }

        // 5. ATTACK
        if (Input.GetMouseButtonDown(0) && Time.time >= lastAttackTime + attackCooldown)
        {
            Attack();
        }

        // 6. ANIMATOR
        if (anim != null)
        {
            anim.SetBool("run", horizontalInput != 0);
            anim.SetBool("grounded", isGrounded());
        }
    }

    private void Attack()
    {
        // 1. Reset timer
        lastAttackTime = Time.time;

        // --- AUDIO LOGIC: ATTACK ---
        if (attackAudioSource != null)
        {
            attackAudioSource.Play(); // PlayOneShot is also good, but Play() works for single clips
        }
        // ---------------------------

        // 2. Play Animation
        if (anim != null) anim.SetTrigger("attack");

        // 3. Detect Enemies
        Vector3 point = (attackPoint == null) ? transform.position : attackPoint.position;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(point, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            Enemy enemyScript = enemy.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                int finalDamage = (maskLogic != null) ? maskLogic.currentAttack : defaultDamage;
                enemyScript.TakeDamage(finalDamage);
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

    public bool IsAttacking()
    {
        return Time.time < lastAttackTime + attackCooldown;
    }
}