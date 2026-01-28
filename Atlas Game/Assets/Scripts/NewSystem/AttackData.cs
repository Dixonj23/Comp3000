using UnityEngine;

public enum LimbType { Head, LeftArm, RightArm, Legs, Torso }
public enum HitReactionType { Light, Heavy, Knockdown }

[CreateAssetMenu(menuName = "Combat/Attack Data")]
public class AttackData : ScriptableObject
{
    [Header("Timing")]
    public float windUp = 0.15f;
    public float active = 0.10f;
    public float recovery = 0.25f;

    [Header("Damage")]
    public int healthDamage = 10;
    public int poiseDamage = 15;
    public int limbDamage = 12;

    [Header("Behavior")]
    public HitReactionType reaction = HitReactionType.Light;
    public bool canBeParried = true;

    [Header("Hitbox")]
    public float hitboxRadius = 0.25f;
    public Vector3 hitboxOffset = new Vector3(0f, 1.1f, 0.6f);
}
