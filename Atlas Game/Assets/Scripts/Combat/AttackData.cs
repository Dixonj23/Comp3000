using UnityEngine;


public enum HitboxAnchor
{
    LeftHand,
    RightHand,
    LeftFoot,
    RightFoot,
    Head,
    Torso,
    Weapon
}

public enum AttackType
{
    Light,
    Heavy,
    Charged,
    Counter
}

public enum AttackBodyType
{
    UpperBody,
    FullBody
}

[CreateAssetMenu(menuName = "Combat/Attack")]
public class AttackData : ScriptableObject
{
    public string attackName;
    public AttackType type;

    [Header("Timing")]
    public float windupTime;
    public float activeTime;
    public float recoveryTime;

    [Header("Damage")]
    public float baseDamage;

    public DamageType damageType;

    [Header("Hitbox")]
    public GameObject hitboxPrefab;
    public HitboxAnchor hitboxAnchor;
    public Vector3 hitboxOffset;
    public Vector3 hitboxSize;

    [Header("Attack Movement")]
    public float lungeDistance = 0.6f;
    public float lungeDuration = 0.15f;

    [Header("Attack Spacing")]
    public float extraCombatGap = 0f;

    [Header("Reactions")]
    public float hitStun;
    public float knockback;

    [Header("Block Interaction")]
    public bool breaksBlock;

    [Header("Animation")]
    public AttackBodyType bodyType;

    [Header("Resource")]
    public float resourceGain = 5f;
}
