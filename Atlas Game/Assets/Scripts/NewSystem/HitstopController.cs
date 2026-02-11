using UnityEngine;
using System.Collections;

public class HitstopController : MonoBehaviour
{
    Animator animator;
    CombatBrain combatBrain;

    bool isInHitstop;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        combatBrain = GetComponent<CombatBrain>();
    }

    public void ApplyHitstop(float duration)
    {
        if (isInHitstop)
            return;

        StartCoroutine(HitstopRoutine(duration));
    }

    IEnumerator HitstopRoutine(float duration)
    {
        isInHitstop = true;

        if (animator != null)
            animator.speed = 0f;

        if (combatBrain != null)
            combatBrain.enabled = false;

        yield return new WaitForSeconds(duration);

        if (animator != null)
            animator.speed = 1f;

        if (combatBrain != null)
            combatBrain.enabled = true;

        isInHitstop = false;
    }
}
