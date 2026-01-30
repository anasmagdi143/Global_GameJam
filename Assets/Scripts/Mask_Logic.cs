using UnityEngine;
using UnityEngine.UI;

public class Mask_Logic : MonoBehaviour
{
    public SpriteRenderer Sprite;
    [SerializeField] private int basehealth = 10;
    [SerializeField] private int baseattack = 20;
    [SerializeField] private float basespeed = 5.0f;

    public MaskData angerMask;
    public MaskData joyMask;

    public int currenthealth { get; private set; }
    public int currentattack { get; private set; }
    public int currentspeed { get; private set; }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CalculateStats(null);

    }

    // Update is called once per frame
    void Update()
    {
        // PRESS 1 for ANGER
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            EquipMask(angerMask);
        }

        // PRESS 2 for JOY
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            EquipMask(joyMask);
        }

        
    }
    void EquipMask(MaskData mask)
    {
        CalculateStats(mask);
    }

    void CalculateStats(MaskData newMask)
    {
        int hpBoost = newMask.healthBonus;
        int attBoost = newMask.attackDamageBonus;
        float spdBoost = newMask.speedBonus;

        currentattack = baseattack + attBoost;
        currenthealth = basehealth + hpBoost;
        currentspeed = (int)(basespeed + spdBoost);

        Debug.Log($"Stats Updated! HP: {currenthealth} | SPD: {currentspeed} | ATK: {currentattack}");

    }

}

