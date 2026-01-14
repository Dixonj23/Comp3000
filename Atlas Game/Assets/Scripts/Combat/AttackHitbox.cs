using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    AttackData attack;
    CombatController owner;
    public Transform followTarget;
    Transform ownerRoot;
    public HitboxAnchor hitboxAnchor;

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

        DodgeController dodge = other.GetComponentInParent<DodgeController>();

        DodgeResult dodgeResult = DodgeResult.None;

        if (dodge)
        {
            dodgeResult = dodge.EvaluateHit();
        }
        

        BlockParryController block = other.GetComponentInParent<BlockParryController>();

        BlockResult result = BlockResult.None;

        if (block)
        {
            result = block.EvaluateHit(transform.position, attack);
        }
            

        BodySectionTag tag = other.GetComponent<BodySectionTag>();
        if (tag != null)
        {
            BodyHealth body = other.GetComponentInParent<BodyHealth>();
            if (body != null)
            {

                CombatResourceController resource =
                        owner.GetComponent<CombatResourceController>();

                if (result == BlockResult.None)
                {
                    body.ApplyHit(tag.sectionId, attack.baseDamage, attack.damageType);
                    if (resource)
                    {
                        resource.Gain(attack.resourceGain);
                    }
                }

                if (result == BlockResult.Blocked)
                {
                    float reduced = block.ModifyIncomingDamage(attack.baseDamage);

                    body.ApplyHit(tag.sectionId, reduced, attack.damageType);
                    if (resource)
                    {
                        resource.Gain(attack.resourceGain / 2);
                    }
                }

                if (result == BlockResult.Parried)
                {
                    ApplyParryCounterDamage(other);
                    return;
                }

                if (result == BlockResult.BlockBroken)
                {
                    body.ApplyHit(tag.sectionId, attack.baseDamage, attack.damageType);
                    if (resource)
                    {
                        resource.Gain(attack.resourceGain / 2);
                    }
                    return;

                }
            }
        }
    }

    void ApplyParryCounterDamage(Collider defender)
    {
        BodyHealth attackerHealth =
            owner.GetComponent<BodyHealth>();

        if (!attackerHealth)
            return;

        string limbSection =
            owner.GetSectionIdForAnchor(attack.hitboxAnchor);


        attackerHealth.ApplyHit(limbSection, attack.baseDamage * 0.5f, DamageType.Bludgeoning);
        
    }



}

