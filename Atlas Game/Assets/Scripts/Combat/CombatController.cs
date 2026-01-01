using System.Collections;
using UnityEngine;


public class CombatController : MonoBehaviour
{
    public Animator animator;
    HitboxAnchorMap anchorMap;
    public bool IsAttacking { get; private set; }
    public bool IsMovementLocked { get; private set; }

    private int combatLayer;
    private int fullBodyAttackLayer;

    void Awake()
    {
        anchorMap = GetComponent<HitboxAnchorMap>();
        combatLayer = animator.GetLayerIndex("Combat");
        fullBodyAttackLayer = animator.GetLayerIndex("FullBodyAttack");
    }

    public void PerformAttack(AttackData attack)
    {
        //Debug.Log("Performing attack: " + attack.attackName);

        if (attack == null)
        {
           // Debug.LogError("PerformAttack called with NULL AttackData");
            return;
        }

        if (IsAttacking) return;
        StartCoroutine(AttackRoutine(attack));
    }
    IEnumerator AttackRoutine(AttackData attack)
    {
        IsAttacking = true;
        
        int layer = attack.bodyType == AttackBodyType.FullBody
        ? fullBodyAttackLayer
        : combatLayer;

        if (attack.bodyType == AttackBodyType.FullBody)
        {
            animator.SetBool("moveLock", true);
        }

        animator.Play(attack.attackName, layer, 0f);

        yield return new WaitForSeconds(attack.windupTime);

        GameObject hitbox = SpawnHitbox(attack);
        yield return new WaitForSeconds(attack.activeTime);
        Destroy(hitbox);

        yield return new WaitForSeconds(attack.recoveryTime);
        IsAttacking = false;
        animator.SetBool("moveLock", false);

        //Debug.Log("Attack ended, IsAttacking = " + IsAttacking);
        GetComponent<PlayerCombatController>()?.OnAttackFinished();
    }

    GameObject SpawnHitbox(AttackData attack)
    {
        Transform anchor = anchorMap.GetAnchor(attack.hitboxAnchor);
        if (!anchor) return null;

        Vector3 spawnPos =
            anchor.position +
            anchor.TransformDirection(attack.hitboxOffset);

        GameObject hb = Instantiate(
            attack.hitboxPrefab,
            spawnPos,
            anchor.rotation
        );

        AttackHitbox hitbox = hb.GetComponent<AttackHitbox>();
        hitbox.Init(this, attack);
        hitbox.followTarget = anchor;

        Physics.SyncTransforms();
        return hb;
    }

    public string GetSectionIdForAnchor(HitboxAnchor anchor)
    {
        return anchor switch
        {
            HitboxAnchor.LeftHand => "LeftArm",
            HitboxAnchor.RightHand => "RightArm",
            HitboxAnchor.LeftFoot => "LeftLeg",
            HitboxAnchor.RightFoot => "RightLeg",
            _ => "Torso"
        };
    }

}

