using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    AttackData attack;
    CombatController owner;

    Transform ownerRoot;
    public Transform followTarget;

    public void Init(CombatController owner, AttackData attack)
    {
        this.owner = owner;
        this.attack = attack;

        // CombatController is root
        ownerRoot = owner.transform;
    }

    void LateUpdate()
    {
        if (followTarget)
        {
            transform.SetPositionAndRotation(
                followTarget.position,
                followTarget.rotation
            );
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Ignore self
        if (other.transform.root == ownerRoot)
            return;

        //dodge
        DodgeController dodge = other.GetComponentInParent<DodgeController>();
        if (dodge != null)
        {
            DodgeResult dodgeResult = dodge.EvaluateHit();
            if (dodgeResult != DodgeResult.None)
                return; // dodged or perfect dodged
        }

        //block/parry
        BlockParryController block = other.GetComponentInParent<BlockParryController>();
        BlockResult blockResult = BlockResult.None;

        if (block != null)
        {
            blockResult = block.EvaluateHit(transform.position, attack);
            if (blockResult == BlockResult.Parried)
            {
                ApplyParryCounterDamage();
                return;
            }
        }

        //hit reaction
        HitReactionController reaction =
            other.GetComponentInParent<HitReactionController>();

        if (reaction != null)
        {
            reaction.React(transform.position);
        }

        //body damage
        BodySectionTag sectionTag = other.GetComponent<BodySectionTag>();
        if (sectionTag == null)
            return;

        BodyHealth body = other.GetComponentInParent<BodyHealth>();
        if (body == null)
            return;

        float finalDamage = attack.baseDamage;

        if (blockResult == BlockResult.Blocked && block != null)
        {
            finalDamage = block.ModifyIncomingDamage(attack.baseDamage);
        }

        body.ApplyHit(
            sectionTag.sectionId,
            finalDamage,
            attack.damageType
        );

        //resource
        CombatResourceController resource =
            owner.GetComponent<CombatResourceController>();

        if (resource != null)
        {
            resource.Gain(
                blockResult == BlockResult.Blocked
                    ? attack.resourceGain * 0.5f
                    : attack.resourceGain
            );
        }
    }

    void ApplyParryCounterDamage()
    {
        BodyHealth attackerHealth =
            owner.GetComponent<BodyHealth>();

        if (attackerHealth == null)
            return;

        if (!attackerHealth.TryGetSectionId(attack.hitboxAnchor, out string sectionId))
            return;

        attackerHealth.ApplyHit(
            sectionId,
            attack.baseDamage * 0.5f,
            DamageType.Bludgeoning
        );
    }

}
