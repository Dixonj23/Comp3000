using UnityEngine;
using System.Collections.Generic;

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
    public float hitstop = 0.05f;

    [Header("Animation")]
    public string animationName;
    public int animatorLayer = 0;
    public float crossFadeTime = 0.1f;

    [Header("Timing")]
    public float attackDuration = 0.6f;

    [Header("Hitbox Timing")]
    public float hitStartTime = 0.15f;
    public float hitEndTime = 0.3f;

    [Header("Hitboxes")]
    public List<HitboxGroup> activeHitboxGroups;

    [Header("Combo")]
    public List<AttackData> comboNext;
}
