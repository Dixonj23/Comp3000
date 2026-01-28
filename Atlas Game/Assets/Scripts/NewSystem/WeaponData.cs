using UnityEngine;

public enum WeaponType { Blunt, Blade, Staff }

[CreateAssetMenu(menuName = "Combat/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public WeaponType type = WeaponType.Blunt;

    [Header("Modifiers")]
    public int bonusHealthDamage = 4;
    public int bonusPoiseDamage = 8;
    public float limbDamageMultiplier = 1.1f;

    [Header("Durability")]
    public int durabilityMax = 12;
    public int durabilityLossOnHit = 1;
    public int durabilityLossOnBlocked = 1;
    public int durabilityLossOnParried = 3;
}
