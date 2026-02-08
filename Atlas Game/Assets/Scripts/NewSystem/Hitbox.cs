using UnityEngine;

public enum HitboxGroup
{
    None,
    LeftArm,
    RightArm,
    LeftLeg,
    RightLeg,
    Head,
    Torso
}

[RequireComponent(typeof(Collider))]
public class Hitbox : MonoBehaviour
{
    AttackExecution execution;
    public HitboxGroup group;

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
        gameObject.SetActive(false);
    }

    public void Arm(AttackExecution exec)
    {
        execution = exec;
        gameObject.SetActive(true);
    }

    public void Disarm()
    {
        execution = null;
        gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (execution == null)
            return;

        if (!other.TryGetComponent(out BodySectionTag section))
            return;

        BodyHealth body = other.GetComponentInParent<BodyHealth>();
        if (body == null)
            return;

        DefensiveController defense = body.GetComponent<DefensiveController>();
        if (defense != null)
        {
            // Parry
            if (defense.CurrentState == DefenseState.ParryWindow)
            {
                HandleParry(body);
                return;
            }

            // Block
            if (defense.CurrentState == DefenseState.Blocking)
            {
                // Prevent multiple block hits from same attack
                if (execution.hitTargets.Contains(body))
                    return;

                execution.hitTargets.Add(body);

                HandleBlock(body);
                return;
            }
        }

        //prevent self hit
        if (body.gameObject == execution.attacker ||
       body.transform.IsChildOf(execution.attacker.transform))
            return;

        // Prevent multi-hit
        if (execution.hitTargets.Contains(body))
            return;

        execution.hitTargets.Add(body);

        body.ApplyHit(
            section.sectionId,
            execution.attack.damage,
            execution.attack.damageType
        );

        HitReactionController reaction = body.GetComponent<HitReactionController>();

        if (reaction != null && reaction.orientationTransform != null)
        {
            HitDirection dir =
                GetHitDirection(reaction.orientationTransform);

            reaction.React(dir, execution.attack.hitstunDuration);

            Debug.DrawRay(
                reaction.orientationTransform.position,
                reaction.orientationTransform.forward,
                Color.blue,
                1f
             );

            Debug.DrawRay(
                reaction.orientationTransform.position,
                (execution.attacker.transform.position - reaction.orientationTransform.position).normalized,
                Color.red,
                1f
            );
        }
    }

    void HandleBlock(BodyHealth defender)
    {
        DefensiveController defense =
       defender.GetComponent<DefensiveController>();

        if (defense != null)
        {
            defense.PlayBlockHit();
        }
    }

    void HandleParry(BodyHealth defender)
    {
        // Cancel attacker attack
        CombatBrain attackerBrain =
            execution.attacker.GetComponent<CombatBrain>();

        if (attackerBrain != null)
            attackerBrain.ForceStagger();

        // Optional effects
        // hitstop
        // sound
        // camera shake
    }

    HitDirection GetHitDirection(Transform defenderOrientation)
    {
        Vector3 toAttacker =
            (execution.attacker.transform.position - defenderOrientation.position).normalized;

        Vector3 forward = defenderOrientation.forward;
        Vector3 right = defenderOrientation.right;

        float forwardDot = Vector3.Dot(forward, toAttacker);
        float rightDot = Vector3.Dot(right, toAttacker);

        if (Mathf.Abs(forwardDot) > Mathf.Abs(rightDot))
            return forwardDot > 0f ? HitDirection.Front : HitDirection.Back;
        else
            return rightDot > 0f ? HitDirection.Right : HitDirection.Left;


    }



}
