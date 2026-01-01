using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class PlayerCombatController : MonoBehaviour
{
    //public ComboBuffer comboBuffer;
    public ComboChainResolver comboChainResolver;
    public CombatController combatController;
    public DodgeController dodgeController;
    public EnhanceState enhance;

    CombatInput? bufferedInput;

    public void HandleInput(CombatInput input)
    {

        if (input == CombatInput.Enhance)
        {
            enhance.Activate();
            return;
        }

        // If an attack is playing, buffer ONE input
        if (combatController.IsAttacking)
        {
            bufferedInput = input;
            return;
        }

        ExecuteInput(input);
    }

    void ExecuteInput(CombatInput input)
    {
        bool enhanced = enhance.isEnhanced || dodgeController.ConsumePerfectDodge();

        AttackData attack = comboChainResolver.ResolveNext(input, enhanced);

        if (enhanced)
            enhance.Consume();


        comboChainResolver.NotifyAttackStarted();
        combatController.PerformAttack(attack);
    }

    public void OnAttackFinished()
    {
        //Debug.Log("OnAttackFinished called");


        if (bufferedInput.HasValue)
        {
            CombatInput next = bufferedInput.Value;
            bufferedInput = null;

            ExecuteInput(next);
        }
    }
}

