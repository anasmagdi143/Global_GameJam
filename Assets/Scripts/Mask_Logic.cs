using UnityEngine;

public class Mask_Logic : MonoBehaviour
{
    [Header("Components")]
    private SpriteRenderer _spriteRenderer;

    [Header("Base Stats")]
    [SerializeField] private int baseHealth = 10;
    [SerializeField] private int baseAttack = 20;
    [SerializeField] private float baseSpeed = 5.0f;
    [SerializeField] private int baseSanity = 50;

    [Header("Mask Inventory")]
    public MaskData idleMask;  // KEY 1 
    public MaskData angerMask; // KEY 2
    public MaskData joyMask;   // KEY 3
    public MaskData fearMask;  // KEY 4

    [Header("Current Stats (Read Only)")]
    public int currentHealth { get; private set; }
    public int currentAttack { get; private set; }
    public int currentSpeed { get; private set; }
    public int currentSanity { get; private set; }

    private MaskData activeMask;

    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();

        currentSanity = baseSanity;

        // Manual Start (No Sanity Cost)
        activeMask = idleMask;
        CalculateStats(idleMask);
        UpdateVisuals(idleMask);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) EquipMask(idleMask);
        if (Input.GetKeyDown(KeyCode.Alpha2)) EquipMask(angerMask);
        if (Input.GetKeyDown(KeyCode.Alpha3)) EquipMask(joyMask);
        if (Input.GetKeyDown(KeyCode.Alpha4)) EquipMask(fearMask);
    }

    void EquipMask(MaskData mask)
    {
        if (activeMask == mask) return;
        Debug.Log($"---> SWITCHING MASK to {(mask != null ? mask.name : "Null")}");

        currentSanity -= 10;
        activeMask = mask;

        CalculateStats(mask);
        UpdateVisuals(mask);
    }

    void UpdateVisuals(MaskData mask)
    {
        if (mask == null) return;

        // ONLY CHANGE THE SPRITE (No Animator code here!)
        if (_spriteRenderer != null && mask.maskSprite != null)
        {
            _spriteRenderer.sprite = mask.maskSprite;
        }
    }

    void CalculateStats(MaskData newMask)
    {
        int hpBoost = (newMask != null) ? newMask.healthBonus : 0;
        int attBoost = (newMask != null) ? newMask.attackDamageBonus : 0;
        float spdBoost = (newMask != null) ? newMask.speedBonus : 0;

        currentAttack = baseAttack + attBoost;
        currentHealth = baseHealth + hpBoost;
        currentSpeed = (int)(baseSpeed + spdBoost);
        Debug.Log($"STATS UPDATED || HP: {currentHealth} | ATK: {currentAttack} | SPD: {currentSpeed} | SANITY: {currentSanity}");
    }

    // Allow enemies to hurt us
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;
        Debug.Log($"Ouch! HP: {currentHealth}");
    }
}