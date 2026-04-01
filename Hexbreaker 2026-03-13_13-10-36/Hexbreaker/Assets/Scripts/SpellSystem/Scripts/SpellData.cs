using UnityEngine;

public enum SpellType
{
    Projectile,
    Laser,
    ExplosiveProjectile,
    Nova,
    BounceProjectile
}

[CreateAssetMenu(menuName = "Spells/Spell")]
public class SpellData : ScriptableObject
{
    public string spellName;

    [Header("Type")]
    public SpellType spellType;

    [Header("Stats")]
    public float damage = 1f;
    public float cooldown = 0.2f;

    [Header("Visual Effects")]
    public GameObject castEffect;

    [Header("Damage Rules")]
    public bool damagePlayer = false;

    [Header("Projectile Settings")]
    public GameObject projectilePrefab;
    public float speed = 10f;

    [Header("Laser Settings")]
    public float range = 10f;
    public float laserDuration = 0.05f;
}