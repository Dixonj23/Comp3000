using UnityEngine;
using System.Collections.Generic;

public class ResourceOrbUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] CombatResourceController resource;
    [SerializeField] List<ResourceOrb> orbs;

    void Awake()
    {
        if (!resource)
            resource = GetComponentInParent<CombatResourceController>();
    }

    void Update()
    {
        if (!resource) return;

        for (int i = 0; i < orbs.Count; i++)
        {
            if (i < resource.CurrentCrystals)
            {
                // Fully filled crystal
                orbs[i].SetFilled(1f, true);
            }
            else if (i == resource.CurrentCrystals)
            {
                // Currently filling crystal
                orbs[i].SetFilled(resource.CurrentFill01, false);
            }
            else
            {
                // Empty crystal
                orbs[i].SetFilled(0f, false);
            }
        }
    }
}
