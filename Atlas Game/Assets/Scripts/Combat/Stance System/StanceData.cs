using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class ComboSequence
{
    public CombatInput[] inputs;
    public AttackData[] attacks;
}

[System.Serializable]
public class StanceTransition
{
    public AttackData triggerAttack;
    public CombatStance nextStance;
}

[CreateAssetMenu(menuName = "Combat/Stance")]
public class StanceData : ScriptableObject
{
    public CombatStance stance;

    [Header("Basic Attacks")]
    public AttackData lightAttack;
    public AttackData heavyAttack;

    [Header("Enhanced Attacks")]
    public AttackData enhancedLight;
    public AttackData enhancedHeavy;

    [Header("Combos (Optional)")]
    public ComboSequence[] combos;

    [Header("Stance Transitions")]
    public StanceTransition[] transitions;
}

