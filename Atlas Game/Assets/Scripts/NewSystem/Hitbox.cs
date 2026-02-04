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
}
