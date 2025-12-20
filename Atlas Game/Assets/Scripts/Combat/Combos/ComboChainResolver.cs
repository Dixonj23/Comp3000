using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComboChainResolver : MonoBehaviour
{
    [SerializeField] private AttackData defaultLightAttack;
    [SerializeField] private AttackData defaultHeavyAttack;
    [SerializeField] private AttackData enhancedLightAttack;
    [SerializeField] private AttackData enhancedHeavyAttack;

    public List<ComboChain> comboChains;
    public float comboTimeout = 0.5f;

    ComboState state = new ComboState();

    public AttackData ResolveNext(CombatInput input, bool isEnhanced)
    {
        float now = Time.time;

        // Try to continue current chain
        if (state.activeChain != null)
        {
            if (state.stepIndex < state.activeChain.links.Count)
            {
                ComboLink link = state.activeChain.links[state.stepIndex];

                if (link.input == input)
                {
                    state.stepIndex++;
                    state.lastInputTime = now;

                    return (isEnhanced && link.enhancedAttack != null)
                        ? link.enhancedAttack
                        : link.normalAttack;
                }
            }
        }

        foreach (var chain in comboChains)
        {
            if (chain.links == null || chain.links.Count == 0) continue;

            ComboLink first = chain.links[0];

            if (first.input == input)
            {
                state.activeChain = chain;
                state.stepIndex = 1;
                state.lastInputTime = now;

                return (isEnhanced && first.enhancedAttack != null)
                    ? first.enhancedAttack
                    : first.normalAttack;
            }
        }

        // Reset if too slow
        if (now - state.lastInputTime > comboTimeout)
            state.Reset();

        return GetDefaultAttack(input, isEnhanced);
    }

    AttackData GetDefaultAttack(CombatInput input, bool enhanced)
    {
        if (input == CombatInput.Light)
            return enhanced && enhancedLightAttack != null
                ? enhancedLightAttack
                : defaultLightAttack;

        if (input == CombatInput.Heavy)
            return enhanced && enhancedHeavyAttack != null
                ? enhancedHeavyAttack
                : defaultHeavyAttack;

        return defaultLightAttack;
    }

    public void NotifyAttackStarted()
    {
        state.lastInputTime = Time.time;
    }


}


