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

}
