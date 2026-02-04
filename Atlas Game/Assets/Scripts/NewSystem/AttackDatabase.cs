using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class AttackDatabase : MonoBehaviour
{
    public List<AttackData> attacks = new();

    public AttackData ResolveAttack(CombatIntent intent)
    {
        var valid = attacks.Where(a =>
            a.attackType == intent.attackType &&
            a.requiredContext == intent.context &&
            a.requiredDirection == intent.direction 
        );

        return valid.FirstOrDefault();
    }
}
