using UnityEngine;

[CreateAssetMenu(fileName = "NewMask", menuName = "Game Jam/Mask")]
public class MaskData : ScriptableObject
{
    [Header("Visuals")]
    public Sprite maskSprite; // Just the image

    [Header("Attribute Modifiers")]
    public int healthBonus;
    public float speedBonus;
    public int attackDamageBonus;
}