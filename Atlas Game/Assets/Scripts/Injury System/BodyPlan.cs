using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Combat/BodyPlan")]

public class BodyPlan : ScriptableObject
{
    public SectionDef[] sections;
}

public enum StatusEffect
{
    None,
    LightStagger,
    HeavyStagger,
    Fracture,
    DeepCut,
    BleedingLight,
    BleedingHeavy,
    Punctured,
    Impaled
}

public class AppliedStatus
{
    public StatusEffect effect;
    public float startTime;
    public float duration;
}

[System.Serializable]
public class SectionDef
{
    public string id;
    public float maxHealth = 50f;

    [Header("Damage thresholds (% of max)")]
    public float bruised = 0.75f;
    public float wounded = 0.5f;
    public float crippled = 0.25f;

    [Header("Damage type thresholds")]
    public float bludgeoning = 10f;
    public float piercing = 10f;
    public float slashing = 10f;

    public List<AppliedStatus> activeStatuses = new();

}

