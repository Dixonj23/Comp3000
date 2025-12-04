using System.Collections.Generic;
using UnityEngine;

public class RagdollHandler : MonoBehaviour
{
    public Dictionary<string, Rigidbody> limbBodies = new Dictionary<string, Rigidbody>();
    public Dictionary<string, Collider> limbColliders = new Dictionary<string, Collider>();

    public AnimatorManager animatorManager;

    [System.Serializable]
    public class LimbBoneMap
    {
        public string sectionID;      // e.g. "LeftArm"
        public Transform bone;        // e.g. LeftUpperArm bone
        public Rigidbody rb;
        public Collider col;
    }

    public LimbBoneMap[] limbBones;
    private Dictionary<string, LimbBoneMap> boneLookup;

    void Awake()
    {

        boneLookup = new Dictionary<string, LimbBoneMap>();

        foreach (var entry in limbBones)
        {
            if (entry != null && entry.bone != null)
                boneLookup.Add(entry.sectionID, entry);
        }

        foreach (var rb in GetComponentsInChildren<Rigidbody>())
        {
            limbBodies[rb.name] = rb;
        }

        foreach (var col in GetComponentsInChildren<Collider>())
        {
            limbColliders[col.name] = col;
        }
    }

    public void ActivateLimbRagdoll(string sectionID)
    {
        if (!boneLookup.TryGetValue(sectionID, out var limb))
            return;

        // enable physics on that limb
        limb.rb.isKinematic = false;
        limb.rb.useGravity = true;

        // allow collider to collide normally
        limb.col.enabled = true;
    }

    public void DisableLimbAnimation(string sectionID)
    {
        if (!boneLookup.TryGetValue(sectionID, out var limb))
            return;

        // Animator writes poses at end of frame,
        // so we disable its influence by forcing write mode:
        limb.bone.localRotation = limb.bone.localRotation;
        limb.bone.localPosition = limb.bone.localPosition;
        limb.bone.gameObject.layer = LayerMask.NameToLayer("LimbRagdoll");
    }

}
