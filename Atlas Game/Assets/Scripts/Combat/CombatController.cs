using System.Collections;
using UnityEngine;

public class CombatController : MonoBehaviour
{
    public Animator animator;
    public Transform hitboxRoot;

    public bool IsAttacking { get; private set; }

    public void PerformAttack(AttackData attack)
    {
        Debug.Log("Performing attack: " + attack.attackName);

        if (attack == null)
        {
            Debug.LogError("PerformAttack called with NULL AttackData");
            return;
        }

        if (IsAttacking) return;
        StartCoroutine(AttackRoutine(attack));
    }
    IEnumerator AttackRoutine(AttackData attack)
    {
        IsAttacking = true;

        animator.Play(attack.attackName);

        yield return new WaitForSeconds(attack.windupTime);

        GameObject hitbox = SpawnHitbox(attack);
        yield return new WaitForSeconds(attack.activeTime);
        Destroy(hitbox);

        yield return new WaitForSeconds(attack.recoveryTime);
        IsAttacking = false;

        Debug.Log("Attack ended, IsAttacking = " + IsAttacking);
        GetComponent<PlayerCombatController>()?.OnAttackFinished();
    }

    GameObject SpawnHitbox(AttackData attack)
    {
        var hb = Instantiate(
            attack.hitboxPrefab,
            hitboxRoot.position + hitboxRoot.TransformDirection(attack.hitboxOffset),
            hitboxRoot.rotation,
            hitboxRoot
        );

        hb.GetComponent<AttackHitbox>().Init(this, attack);
        return hb;
    }
}

