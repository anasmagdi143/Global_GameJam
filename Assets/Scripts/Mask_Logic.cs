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
    [SerializeField] private int damage = 10;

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
        // 1. Find the SpriteRenderer component
        _spriteRenderer = GetComponent<SpriteRenderer>();

        // 2. Set Sanity to Full (50)
        currentSanity = baseSanity;

        // 3. MANUAL EQUIP (This is the fix!)
        // Instead of calling EquipMask() which costs 10 sanity,
        // we just set the variables manually for free.
        activeMask = idleMask;

        // Calculate the stats for the idle mask
        CalculateStats(idleMask);

        // Set the sprite manually
        if (idleMask != null && idleMask.maskSprite != null)
        {
            _spriteRenderer.sprite = idleMask.maskSprite;
        }

      
    }

    void Update()
    {
        // KEY 1: IDLE (Reset to normal)
        if (Input.GetKeyDown(KeyCode.Alpha1)) EquipMask(idleMask);
        // KEY 2: ANGER
        if (Input.GetKeyDown(KeyCode.Alpha2)) EquipMask(angerMask);
        // KEY 3: JOY
        if (Input.GetKeyDown(KeyCode.Alpha3)) EquipMask(joyMask);
        // KEY 4: FEAR
        if (Input.GetKeyDown(KeyCode.Alpha4)) EquipMask(fearMask);

        if (Input.GetKeyDown(KeyCode.I)) TakeDamage();
    }

    void EquipMask(MaskData mask)
    {
        // 1. Guard Clause: Don't switch if we are already wearing it
        if (activeMask == mask) return;

        // 2. Pay the cost (Only happens when YOU press a button)
        currentSanity -= 10;
        if (currentSanity < 0) currentSanity = 0;

        // 3. Update the active mask reference
        activeMask = mask;

        // 4. Calculate Stats
        CalculateStats(mask);

        // 5. Change Sprite
        if (mask != null && mask.maskSprite != null)
        {
            _spriteRenderer.sprite = mask.maskSprite;
        }

        // Debug
        Debug.Log($"Switched Mask! Sanity: {currentSanity}");
    }

    void CalculateStats(MaskData newMask)
    {
        int hpBoost = (newMask != null) ? newMask.healthBonus : 0;
        int attBoost = (newMask != null) ? newMask.attackDamageBonus : 0;
        float spdBoost = (newMask != null) ? newMask.speedBonus : 0;

        currentAttack = baseAttack + attBoost;
        currentHealth = baseHealth + hpBoost;
        currentSpeed = (int)(baseSpeed + spdBoost);

        // Updated Debug Log
        Debug.Log($"Stats: HP {currentHealth} | SPD {currentSpeed} | ATK {currentAttack} | Sanity {currentSanity}");
    }
    public void TakeDamage(int damageToPlayer)
    {
      currentHealth-= damage;
        if (currentHealth < 0)
        {
            Debug.Log("U have died");
            currentHealth = 0;
        }
        Debug.Log($"You have dealt {damage} u have {currentHealth} remaining");
       
    }
}