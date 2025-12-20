using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class DummyCombatController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] PlayerCombatController combatController;
    [SerializeField] CombatController coreCombatController; // the one that has IsAttacking

    [Header("Combo Pattern")]
    [SerializeField]
    List<CombatInput> comboSequence =
        new List<CombatInput> { CombatInput.Light, CombatInput.Light, CombatInput.Heavy };

    [Header("Timing")]
    [Tooltip("Optional small delay after an attack ends, for nicer rhythm.")]
    [SerializeField] float delayAfterEachAttack = 0.05f;

    [Tooltip("Delay between full combo loops.")]
    [SerializeField] float timeBetweenCombos = 1.5f;

    Coroutine routine;

    void Awake()
    {
        if (!combatController)
            combatController = GetComponent<PlayerCombatController>();

        if (!coreCombatController)
            coreCombatController = GetComponent<CombatController>();
    }

    void OnEnable()
    {
        routine = StartCoroutine(ComboLoop());
    }

    void OnDisable()
    {
        if (routine != null)
            StopCoroutine(routine);
    }

    IEnumerator ComboLoop()
    {
        yield return new WaitForSeconds(1f); // small startup delay

        while (true)
        {
            for (int i = 0; i < comboSequence.Count; i++)
            {
                // Wait until we're allowed to start an attack
                yield return new WaitUntil(() => coreCombatController != null && !coreCombatController.IsAttacking);

                // Send the next combo input
                combatController.HandleInput(comboSequence[i]);

                // Wait until that attack actually starts (prevents double-firing if something blocks it)
                yield return new WaitUntil(() => coreCombatController != null && coreCombatController.IsAttacking);

                // Wait until it finishes
                yield return new WaitUntil(() => coreCombatController != null && !coreCombatController.IsAttacking);

                if (delayAfterEachAttack > 0f)
                    yield return new WaitForSeconds(delayAfterEachAttack);
            }

            yield return new WaitForSeconds(timeBetweenCombos);
        }
    }
}

