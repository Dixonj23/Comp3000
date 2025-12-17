using UnityEngine;

public class HitReactionController : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] HitReactionProfile reactionProfile;
    [SerializeField] string reactionLayerName = "HitReaction";
    [SerializeField] Transform directionReference;


    int reactionLayer;
    bool reacting;

    void Awake()
    {
        if (!animator)
            animator = GetComponent<Animator>();

        reactionLayer = animator.GetLayerIndex(reactionLayerName);
        
        if (!directionReference)
            directionReference = animator.transform;
    }

    public void React(Vector3 hitSourcePosition)
    {
        if (reacting || reactionProfile == null)
            return;

        HitDirection direction = CalculateDirection(hitSourcePosition);
        string stateName = GetStateForDirection(direction);

        if (string.IsNullOrEmpty(stateName))
            return;

        reacting = true;

        animator.SetLayerWeight(reactionLayer, 1f);
        //Debug.Log("playing reaction:" + stateName);
        animator.Play(stateName, reactionLayer, 0f);

        Invoke(nameof(EndReaction), reactionProfile.reactionDuration);
    }

    void EndReaction()
    {
        animator.SetLayerWeight(reactionLayer, 0f);
        reacting = false;
    }

    HitDirection CalculateDirection(Vector3 hitSource)
    {

        Vector3 toSource = (hitSource - transform.position).normalized;

        Vector3 local = directionReference.InverseTransformDirection(toSource);

        //Debug.DrawLine(transform.position, hitSource, Color.yellow, 0.5f);


        if (Mathf.Abs(local.x) > Mathf.Abs(local.z))
            return local.x > 0 ? HitDirection.Right : HitDirection.Left;
        else
            return local.z > 0 ? HitDirection.Front : HitDirection.Back;
    }

    string GetStateForDirection(HitDirection dir)
    {
        return dir switch
        {
            HitDirection.Front => reactionProfile.frontHitState,
            HitDirection.Back => reactionProfile.backHitState,
            HitDirection.Left => reactionProfile.leftHitState,
            HitDirection.Right => reactionProfile.rightHitState,
            _ => null
        };
    }
}
