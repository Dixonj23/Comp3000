using System.Collections;
using UnityEngine;

public class AnimatorRefreshOnStart : MonoBehaviour
{
    [SerializeField] Animator animator;

    IEnumerator Start()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        yield return null;

        animator.enabled = false;
        yield return null;
        animator.enabled = true;

        animator.Rebind();
        animator.Update(0f);
    }
}