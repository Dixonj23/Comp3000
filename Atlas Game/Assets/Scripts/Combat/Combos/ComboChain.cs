using System.Collections.Generic;
using UnityEngine;

public enum CombatInput
{
    Light,
    Heavy,
    Enhance,
    Forward,
    Back
}

[CreateAssetMenu(menuName = "Combat/Combo Chain")]
public class ComboChain : ScriptableObject
{
    public string comboName;

    public List<ComboLink> links;

    public float maxInputGap = 0.4f;
}

[System.Serializable]
public class ComboLink
{
    public CombatInput input;
    public AttackData normalAttack;
    public AttackData enhancedAttack;
}
