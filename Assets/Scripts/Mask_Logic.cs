using UnityEngine;

public class Mask_Logic : MonoBehaviour
{
    [Header("Visual Setup")]
    [SerializeField] private SpriteRenderer visualRenderer;

    [Header("Floating Animation")]
    [SerializeField] private float floatSpeed = 2f;  // How fast?
    [SerializeField] private float floatHeight = 0.1f; // How far?
    private Vector3 initialLocalPosition; // Stores where the child started

    [Header("Base Stats")]
    [SerializeField] private int baseHealth = 10;
    [SerializeField] private int baseAttack = 20;
    [SerializeField] private float baseSpeed = 5.0f;
    [SerializeField] private int baseSanity = 50;

    [Header("Mask Inventory")]
    public MaskData idleMask;
    public MaskData angerMask;
    public MaskData joyMask;
    public MaskData fearMask;

    // Properties
    public int currentHealth { get; private set; }
    public int currentAttack { get; private set; }
    public int currentSpeed { get; private set; }
    public int currentSanity { get; private set; }

    private MaskData activeMask;

    // --- NEW REFERENCE ---
    private PlayerMovement movementScript;

    void Start()
    {
        if (visualRenderer == null)
        {
            visualRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        // Remember where the child was placed originally
        if (visualRenderer != null)
        {
            initialLocalPosition = visualRenderer.transform.localPosition;
        }

        // --- NEW: FIND THE MOVEMENT SCRIPT ---
        movementScript = GetComponent<PlayerMovement>();

        currentSanity = baseSanity;
        EquipMask(idleMask);
    }

    void Update()
    {
        // 1. INPUT
        if (Input.GetKeyDown(KeyCode.Alpha1)) EquipMask(idleMask);
        if (Input.GetKeyDown(KeyCode.Alpha2)) EquipMask(angerMask);
        if (Input.GetKeyDown(KeyCode.Alpha3)) EquipMask(joyMask);
        if (Input.GetKeyDown(KeyCode.Alpha4)) EquipMask(fearMask);

        // 2. FLOATING ANIMATION
        if (visualRenderer != null)
        {
            // Math: Calculate a new Y based on Time
            float newY = Mathf.Sin(Time.time * floatSpeed) * floatHeight;

            // Apply it relative to the original position
            visualRenderer.transform.localPosition = initialLocalPosition + new Vector3(0, newY, 0);
        }
    }

    void EquipMask(MaskData mask)
    {
        if (activeMask == mask) return;

        if (activeMask != null)
        {
            currentSanity -= 10;
            Debug.Log($"🧠 Sanity Drained! Remaining: {currentSanity}");
        }

        if (currentSanity <= 0)
        {
            DieOfMadness();
            return;
        }

        activeMask = mask;
        CalculateStats(mask);

        if (visualRenderer != null && mask != null && mask.maskSprite != null)
        {
            visualRenderer.sprite = mask.maskSprite;
        }

        Debug.Log($"Equipped {mask.name} | ATK: {currentAttack} | SPD: {currentSpeed}");
    }

    void DieOfMadness()
    {
        Debug.Log("<color=red> SANITY REACHED 0. The Player has been consumed by the masks.</color>");
        Destroy(gameObject);
    }

    void CalculateStats(MaskData newMask)
    {
        int hpBoost = (newMask != null) ? newMask.healthBonus : 0;
        int attBoost = (newMask != null) ? newMask.attackDamageBonus : 0;
        float spdBoost = (newMask != null) ? newMask.speedBonus : 0;

        currentAttack = baseAttack + attBoost;
        currentHealth = baseHealth + hpBoost;
        currentSpeed = (int)(baseSpeed + spdBoost);
    }

    // --- UPDATED TAKE DAMAGE FUNCTION ---
    public void TakeDamage(int damage)
    {
        // 1. INVINCIBILITY CHECK
        // If we found the movement script AND the player is currently attacking...
        if (movementScript != null && movementScript.IsAttacking())
        {
            Debug.Log("🛡️ BLOCKED! Player is invincible while attacking.");
            return; // EXIT FUNCTION IMMEDIATELY (Ignore Damage)
        }

        // 2. Apply Damage Normaly
        currentHealth -= damage;
        Debug.Log($"Player HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            Debug.Log("Player died from damage!");
            Destroy(gameObject);
        }
    }
}