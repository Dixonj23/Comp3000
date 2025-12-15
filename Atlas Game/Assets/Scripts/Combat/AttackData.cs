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

    [Range(0, 1)] public float bludgeoning;
    [Range(0, 1)] public float slashing;
    [Range(0, 1)] public float piercing;

    [Header("Hitbox")]
    public GameObject hitboxPrefab;
    public HitboxAnchor hitboxAnchor;
    public Vector3 hitboxOffset;
    public Vector3 hitboxSize;

    [Header("Reactions")]
    public float hitStun;
    public float knockback;
}
