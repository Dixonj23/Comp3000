using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    AttackData attack;
    CombatController owner;

    public void Init(CombatController owner, AttackData attack)
    {
        this.owner = owner;
        this.attack = attack;
    }

    void OnTriggerEnter(Collider other)
    {
        var tag = other.GetComponent<BodySectionTag>();
        if (tag != null)
        {
            var body = other.GetComponentInParent<BodyHealth>();
            if (body != null)
            {
                ApplyDamage(body, tag);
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

