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
        {
            Debug.Log("execution null");
            return;
        }


        if (!other.TryGetComponent(out BodySectionTag section))
        {
            //Debug.Log("No BodySectionTag on: " + other.name);
            return;
        }

        BodyHealth body = other.GetComponentInParent<BodyHealth>();
        if (body == null)
        {
            Debug.Log("body null");
            return;
        }

        InvulnerabilityController invuln = body.GetComponentInParent<InvulnerabilityController>();

        if (invuln != null && invuln.IsInvulnerable)
        {
            Debug.Log("invuln");
            return; // attack passes through
        }

        DefensiveController defense = body.GetComponentInParent<DefensiveController>();
        if (defense != null)
        {
            // If blocking input and is blocking from front
            if (defense.CurrentState != DefenseState.None && IsWithinBlockAngle(defense))
            {
                //Parry
                if (defense.CurrentState == DefenseState.ParryWindow)
                {
                    Debug.Log("parried");
                    HandleParry(body);
                    return;
                }

                //Block
                if (defense.CurrentState == DefenseState.Blocking)
                {
                    if (execution.hitTargets.Contains(body))
                        return;

                    Debug.Log("blocked");
                    execution.hitTargets.Add(body);
                    HandleBlock(body);
                    return;
                }

                //Fallthrough
                Debug.Log("not blocked, outside angle");

            }
            //not blocking properly
            else
            {
                //get hit normally

                //prevent self hit
                if (body.gameObject == execution.attacker ||
                body.transform.IsChildOf(execution.attacker.transform))
                {
                    //Debug.Log("self hit");
                    return;
                }

                // Prevent multi-hit
                if (execution.hitTargets.Contains(body))
                {
                    //Debug.Log("multi hit");
                    return;
                }

                execution.hitTargets.Add(body);

                body.ApplyHit(
                    section.sectionId,
                    execution.attack.damage,
                    execution.attack.damageType
                );

                //Hit reactions
                HitReactionController reaction = body.GetComponentInParent<HitReactionController>();

                if (reaction != null && reaction.orientationTransform != null)
                {
                    HitDirection dir =
                        GetHitDirection(reaction.orientationTransform);

                    reaction.React(dir, execution.attack.hitstunDuration);


                }

                //hitstop
                HitstopController attackerStop = execution.attacker.GetComponent<HitstopController>();

                HitstopController defenderStop = body.GetComponentInParent<HitstopController>();

                float stopDuration = execution.attack.hitstopDuration;

                //small push
                body.transform.position -= body.transform.forward * 0.02f;

                if (attackerStop != null)
                    attackerStop.ApplyHitstop(stopDuration);

                if (defenderStop != null)
                    defenderStop.ApplyHitstop(stopDuration);

                print(section.sectionId + " damaged for " + execution.attack.damage);
            }
        }

        //defence null
        //Debug.Log("null defence");
    }



    void HandleBlock(BodyHealth defender)
    {
        DefensiveController defense =
       defender.GetComponent<DefensiveController>();


        if (defense != null)
        {
            defense.PlayBlockHit();
        }

        //hitstop
        if(execution != null)
        {
            float stopDuration = execution.attack.hitstopDuration * 0.7f;
        }
        

    }

    void HandleParry(BodyHealth defender)
    {
        // Cancel attacker attack
        CombatBrain attackerBrain =
            execution.attacker.GetComponent<CombatBrain>();

        if (attackerBrain != null)
            attackerBrain.ForceStagger();

        //hitstop
        if (execution != null)
        {
            float stopDuration = execution.attack.hitstopDuration * 1.5f;
        }
        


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

    bool IsWithinBlockAngle(DefensiveController defense)
    {
        Transform facing = defense.facingTransform != null
            ? defense.facingTransform
            : defense.transform;

        Vector3 toAttacker =
            (execution.attacker.transform.position - facing.position);
        toAttacker.y = 0f;

        Vector3 forward = facing.forward;
        forward.y = 0f;

        float angle = Vector3.Angle(forward, toAttacker);
        return angle <= defense.blockAngle * 0.5f;

    }

}
