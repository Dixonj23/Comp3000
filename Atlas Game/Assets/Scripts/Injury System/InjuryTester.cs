using UnityEngine;

public class InjuryTester : MonoBehaviour
{

    void OnTriggerEnter(Collider other)
    {
        var tag = other.GetComponent<BodySectionTag>();
        if (tag != null)
        {
            var body = other.GetComponentInParent<BodyHealth>();
            if (body != null)
            {
                body.ApplyHit(tag.sectionId, 10f);
                print(tag.sectionId + " damaged for " + 10f); //example 10 damage
            }
        }
    }

}
