using Mono.Cecil;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class PlayerCombatController : MonoBehaviour
{
    //public ComboBuffer comboBuffer;
    public ComboChainResolver comboChainResolver;
    public CombatController combatController;
    public DodgeController dodgeController;
    public EnhanceState enhance;

    CombatResourceController resource;
    CombatInput? bufferedInput;

    public void Awake()
    {
        resource = GetComponent<CombatResourceController>();
    }
    public void HandleInput(CombatInput input)
    {

        if (input == CombatInput.Enhance)
        {
            if (input == CombatInput.Enhance)
            {
                if (enhance.isEnhanced)
                    return; // already empowered

                if (resource != null && resource.Spend(1))
                {
                    enhance.Activate();
                    Debug.Log("Empower activated (1 crystal spent)");
                }
                else
                {
                    Debug.Log("Not enough crystals to empower");
                }
            }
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

