using UnityEngine;

public enum WeaponClass
{
    Unarmed,
    Punch,
    Kick,
    Sword,
    Dagger,
    Hammer,
    Spear,
    Axe,
    Club
}

[CreateAssetMenu(fileName = "WeaponData", menuName = "Combat/Weapon")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public WeaponClass weaponClass;

    [Header("Base Damage")]
    public float baseDamage = 10f;

    [Header("Damage Type")]
    public DamageType damageType;

    [Header("Attack Speed / Feel")]
    public float attackCooldown = 0.4f;
    public float comboMultiplier = 1f;
    public float criticalMultiplier = 1.5f;

    [Header("Hitbox References")]
    public GameObject hitboxPrefab;
}
