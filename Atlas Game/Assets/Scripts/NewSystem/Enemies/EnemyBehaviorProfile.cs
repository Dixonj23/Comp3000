using UnityEngine;

[CreateAssetMenu(menuName = "AI/Enemy Behavior Profile")]
public class EnemyBehaviorProfile : ScriptableObject
{
    [Header("Movement")]
    public bool canStrafe = true;
    public bool alwaysApproach = true;

    [Header("Combat")]
    public bool canBlock = true;
    public bool canDodge = true;

    [Header("Decision")]
    public float aggression = 0.7f;       // how often attacks
    public float reactionDelay = 0.2f;    // delay before actions
}