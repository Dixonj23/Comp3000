using UnityEngine;

public class StanceController : MonoBehaviour
{
    [Header("Stances")]
    public StanceSet stanceSet;
    public CombatStance currentStance;

    public bool IsEnhanced { get; private set; }

    //stance control
    public void SetStanceFromCamera(Vector2 input)
    {
        if (input.sqrMagnitude < 0.25f)
            return; // deadzone

        input.Normalize();

        if (input.y >= 0f)
        {
            currentStance =
                input.x >= 0f
                    ? CombatStance.TopRight
                    : CombatStance.TopLeft;
        }
        else
        {
            currentStance =
                input.x >= 0f
                    ? CombatStance.BottomRight
                    : CombatStance.BottomLeft;
        }
    }

    //attack resolution
    public AttackData ResolveAttack(CombatInput input, bool enhanced)
    {
        StanceData stance = stanceSet.Get(currentStance);
        if (!stance)
            return null;

        return input switch
        {
            CombatInput.Light => enhanced && stance.enhancedLight ? stance.enhancedLight : stance.lightAttack,
            CombatInput.Heavy => enhanced && stance.enhancedHeavy ? stance.enhancedHeavy : stance.heavyAttack,
            _ => null
        };
    }

    //enhance
    public void ActivateEnhance()
    {
        IsEnhanced = true;
    }

    public void ConsumeEnhance()
    {
        IsEnhanced = false;
    }
}


