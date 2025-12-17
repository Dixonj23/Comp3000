using System.Collections;
using UnityEngine;

public class WeaponHitbox : MonoBehaviour
{
    public WeaponHandler handler;
    private Vector3 lastPos;

    void Update()
    {
        lastPos = transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        HitReactionController reaction =
            other.GetComponentInParent<HitReactionController>();

        if (reaction)
        {
            reaction.React(transform.position);
        }

        var tag = other.GetComponent<BodySectionTag>();
        if (tag != null)
        {
            var body = other.GetComponentInParent<BodyHealth>();
            if (body != null)
            {
              
                body.ApplyHit(tag.sectionId, handler.equippedWeapon.baseDamage, handler.equippedWeapon.damageType);
            }
        }
    }

}
