using UnityEngine;
using System;
using System.Collections.Generic;

public class LimbManager : MonoBehaviour
{
    public List<Limb> limbs = new();

    public event Action<LimbType, LimbState> OnLimbStateChanged;

    public Limb Get(LimbType type) => limbs.Find(l => l.type == type);

    public void ApplyDamage(LimbType type, int dmg)
    {
        var limb = Get(type);
        if (limb == null) return;

        var prev = limb.state;
        limb.ApplyLimbDamage(dmg);

        if (prev != limb.state)
            OnLimbStateChanged?.Invoke(type, limb.state);
    }
}
