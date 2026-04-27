using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class AttackDatabase : MonoBehaviour
{
    [Header("Default / Current Attacks")]
    public List<AttackData> attacks = new();

    [Header("Optional Boss Stage Attack Sets")]
    public List<AttackData> stage1Attacks = new();
    public List<AttackData> stage2Attacks = new();
    public List<AttackData> stage3Attacks = new();

    public AttackData ResolveAttack(CombatIntent intent)
    {
        var valid = attacks.Where(a =>
            a.attackType == intent.attackType &&
            a.requiredContext == intent.context &&
            a.requiredDirection == intent.direction
        );

        return valid.FirstOrDefault();
    }

    public void SetAttacks(List<AttackData> newAttacks)
    {
        if (newAttacks == null)
        {
            Debug.LogWarning($"{name}: Tried to assign null attack list.");
            return;
        }

        attacks = new List<AttackData>(newAttacks);
    }

    public void SetBossStage(int stage)
    {
        switch (stage)
        {
            case 1:
                SetAttacks(stage1Attacks);
                break;

            case 2:
                SetAttacks(stage2Attacks);
                break;

            case 3:
                SetAttacks(stage3Attacks);
                break;

            default:
                Debug.LogWarning($"{name}: Unknown boss stage {stage}");
                break;
        }
    }
}