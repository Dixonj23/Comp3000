using UnityEngine;
using System.Collections.Generic;

public enum HitReactionType
{
    None,
    LightHit,
    HeavyHit,
    Stagger,
    Knockdown,
    Blocked,
    Parried
}


[CreateAssetMenu(menuName = "Combat/Attack Data")]
public class AttackData : ScriptableObject
{
    [Header("Identity")]
    public string attackName;
    public AttackType attackType;          // Light / Heavy
    public AttackContext requiredContext;   // Idle / Moving / Sprint / Dodge
    public AttackDirection requiredDirection; // Neutral / Forward / Left / Right / Back
    public LimbBias limbBias;               // Any / Head / Arms / Legs / Upper

    [Header("Combat")]
    public float damage = 10f;
    public DamageType damageType;

    [Header("Animation")]
    public string animationName;
    public int animatorLayer = 0;
    public float crossFadeTime = 0.1f;

    [Header("Timing")]
    public float attackDuration = 0.6f;

    [Header("Hitstop")]
    public float hitstopDuration = 0.05f; //light: 0.03f, Heavy: 0.06f, Big hits: 0.1f

    [Header("Hitbox Timing")]
    public float hitStartTime = 0.15f;
    public float hitEndTime = 0.3f;

    [Header("Hitboxes")]
    public List<HitboxGroup> activeHitboxGroups;

    [Header("Hit Reaction")]
    public HitReactionType reactionType = HitReactionType.LightHit;
    public float hitstunDuration = 0.25f; //light: 0.15f, Heavy: 0.35, Big hits: 0.6

    [Header("Combo")]
    public List<AttackData> comboNext;

    [Header("Movement")]
    public float forwardMovement;
    public float lateralMovement;
    
}
