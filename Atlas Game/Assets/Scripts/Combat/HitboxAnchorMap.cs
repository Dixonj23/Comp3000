using UnityEngine;
using System.Collections.Generic;

public class HitboxAnchorMap : MonoBehaviour
{
    [System.Serializable]
    public struct AnchorEntry
    {
        public string id;
        public HitboxAnchor anchor;
        public Transform transform;
    }

    public List<AnchorEntry> anchors;

    Dictionary<HitboxAnchor, Transform> lookup;

    void Awake()
    {
        lookup = new Dictionary<HitboxAnchor, Transform>();
        foreach (var entry in anchors)
            lookup[entry.anchor] = entry.transform;
    }

    public Transform GetAnchor(HitboxAnchor anchor)
    {
        if (lookup.TryGetValue(anchor, out var t))
            return t;

        Debug.LogError($"Missing hitbox anchor: {anchor}");
        return null;
    }
}

