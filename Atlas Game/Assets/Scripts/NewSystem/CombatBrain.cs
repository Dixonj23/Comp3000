using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CombatIntentResolver))]
public class CombatBrain : MonoBehaviour
{
    CombatIntentResolver intentResolver;
    AttackDatabase attackDatabase;
    Animator animator;

    bool isAttacking;
    CombatIntent currentIntent;

    AttackExecution currentExecution;
    float attackTimer;
    bool hitboxActive;

    Hitbox[] hitboxes;

    void Awake()
    {
        intentResolver = GetComponent<CombatIntentResolver>();
        attackDatabase = GetComponent<AttackDatabase>();
        animator = GetComponentInChildren<Animator>();
        hitboxes = GetComponentsInChildren<Hitbox>(true);
    }

    void Update()
    {
        if (isAttacking)
            return;

        if (intentResolver.HasBufferedIntent(out CombatIntent intent))
        {
            AttackData attack = attackDatabase.ResolveAttack(intent);

            if (attack != null)
            {
                currentIntent = intent;
                intentResolver.ConsumeIntent();
                PerformAttack(attack);
            }
        }
    }

    void PerformAttack(AttackData attack)
    {
        isAttacking = true;
        attackTimer = 0f;
        hitboxActive = false;

        currentExecution = new AttackExecution(attack, currentIntent, gameObject);

        animator.CrossFade(
        attack.animationName,
        attack.crossFadeTime,
        attack.animatorLayer
        );


        StopAllCoroutines();
        StartCoroutine(AttackRoutine());
    }

    // Animation Event
    IEnumerator AttackRoutine()
    {
        while (attackTimer < currentExecution.attack.attackDuration)
        {
            attackTimer += Time.deltaTime;

            if (!hitboxActive && attackTimer >= currentExecution.attack.hitStartTime)
            {
                EnableHitboxes();
            }

            if (hitboxActive && attackTimer >= currentExecution.attack.hitEndTime)
            {
                DisableHitboxes();
            }

            yield return null;
        }

        EndAttack();
    }


    void EnableHitboxes()
    {
        hitboxActive = true;

        foreach (var hb in hitboxes)
        {
            if (currentExecution.attack.activeHitboxGroups.Contains(hb.group))
            {
                hb.Arm(currentExecution);
            }
        }
    }

    void DisableHitboxes()
    {
        hitboxActive = false;

        foreach (var hb in hitboxes)
        {
            hb.Disarm();
        }
    }

    void EndAttack()
    {
        DisableHitboxes();
        currentExecution = null;
        isAttacking = false;
    }


}
