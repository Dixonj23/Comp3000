using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    AttackData attack;
    CombatController owner;
    public Transform followTarget;
    Transform ownerRoot;

    public void Init(CombatController owner, AttackData attack)
    {
        this.owner = owner;
        this.attack = attack;
        ownerRoot = owner.transform.root;
    }

    void LateUpdate()
    {
        if (followTarget)
            transform.SetPositionAndRotation(
                followTarget.position,
                followTarget.rotation
            );
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.transform.root == ownerRoot)
            return;

        HitReactionController reaction =
            other.GetComponentInParent<HitReactionController>();

        if (reaction)
        {
            reaction.React(transform.position);
        }

        BodySectionTag tag = other.GetComponent<BodySectionTag>();
        if (tag != null)
        {
            BodyHealth body = other.GetComponentInParent<BodyHealth>();
            if (body != null)
            {
                //ApplyDamage(body, tag);
                body.ApplyHit(tag.sectionId, 10, DamageType.Bludgeoning);
            }
        }
    }

    void ApplyDamage(BodyHealth body, BodySectionTag tag)
    {
        body.ApplyHit(tag.sectionId, attack.baseDamage * attack.bludgeoning, DamageType.Bludgeoning);
        body.ApplyHit(tag.sectionId, attack.baseDamage * attack.piercing, DamageType.Piercing);
        body.ApplyHit(tag.sectionId, attack.baseDamage * attack.slashing, DamageType.Slashing);
    }
}

