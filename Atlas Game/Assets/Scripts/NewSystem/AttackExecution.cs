using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

public class AttackExecution
{
    public AttackData attack;
    public CombatIntent intent;
    public GameObject attacker;

    public HashSet<BodyHealth> hitTargets = new();

    public AttackExecution(AttackData attack, CombatIntent intent, GameObject attacker)
    {
        this.attack = attack;
        this.intent = intent;
        this.attacker = attacker;
    }
}
