using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DummyCombatController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] PlayerCombatController combatController;

    [Header("Combo Pattern")]
    [SerializeField]
    List<CombatInput> comboSequence =
        new List<CombatInput> {
            CombatInput.Light,
            CombatInput.Light,
            CombatInput.Heavy
        };

    [Header("Timing")]
    [SerializeField] float timeBetweenInputs = 0.2f;
    [SerializeField] float timeBetweenCombos = 1.5f;

    Coroutine routine;

    void Awake()
    {
        if (!combatController)
            combatController = GetComponent<PlayerCombatController>();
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
            // Perform the combo
            foreach (var input in comboSequence)
            {
                combatController.HandleInput(input);
                yield return new WaitForSeconds(timeBetweenInputs);
            }

            // Wait before repeating
            yield return new WaitForSeconds(timeBetweenCombos);
        }
    }
}

