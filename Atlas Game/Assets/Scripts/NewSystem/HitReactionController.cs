using UnityEngine;
using System.Collections;

public enum HitDirection
{
    Front,
    Back,
    Left,
    Right
}


public class HitReactionController : MonoBehaviour
{
    Animator animator;
    CombatBrain combatBrain;

    public Transform orientationTransform;

    int reactLayerIndex;
    bool isReacting;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        combatBrain = GetComponent<CombatBrain>();
        reactLayerIndex = animator.GetLayerIndex("HitReaction");
    }

    public void React(HitDirection direction, float duration)
    {
        if (isReacting)
            return;


        StartCoroutine(ReactionRoutine(direction, duration));
    }

    IEnumerator ReactionRoutine(HitDirection direction, float duration)
    {
        isReacting = true;

        //cancel block animation visually
        DefensiveController defense =
       GetComponent<DefensiveController>();

        if (defense != null)
            defense.InterruptBlock();

        // Stop current attack if needed
        if (combatBrain != null)
        { 
            combatBrain.ForceStagger();
            //combatBrain.DisableActions(0.5f);
        }

        PlayDirectionalReaction(direction);

        yield return new WaitForSeconds(duration);

        isReacting = false;
    }

    void PlayDirectionalReaction(HitDirection dir)
    {
        //Debug.Log(dir);
        switch (dir)
        {
            case HitDirection.Front:
                animator.CrossFade("Front_Hit", 0.05f, reactLayerIndex);
                break;
            case HitDirection.Back:
                animator.CrossFade("Back_Hit", 0.05f, reactLayerIndex);
                break;
            case HitDirection.Left:
                animator.CrossFade("Left_Hit", 0.05f, reactLayerIndex);
                break;
            case HitDirection.Right:
                animator.CrossFade("Right_Hit", 0.05f, reactLayerIndex);
                break;
        }
    }
}
