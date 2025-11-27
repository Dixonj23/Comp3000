using UnityEngine;

public class InjuryTester : MonoBehaviour
{
    public float damage = 1f;

    void OnTriggerEnter(Collider other)
    {
        var tag = other.GetComponent<BodySectionTag>();
        if (tag != null)
        {
            var body = other.GetComponentInParent<BodyHealth>();
            if (body != null)
            {
                body.ApplyHit(tag.sectionId, damage);
                print(tag.sectionId + " damaged for " + damage); //example 10 damage
            }
        }
    }

}
