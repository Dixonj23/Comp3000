using System.Collections;
using UnityEngine;
using UnityEngine.Windows;

public class CombatBrain : MonoBehaviour
{
    CombatIntentResolver intentResolver;
    AttackDatabase attackDatabase;
    Animator animator;
    InputManager input;
    DefensiveController defensiveController;

    public bool isAttacking;
    CombatIntent currentIntent;

    AttackExecution currentExecution;
    float attackTimer;
    bool hitboxActive;

    Hitbox[] hitboxes;

    bool wasBlocking;

    [SerializeField] bool isPlayerControlled = false;

    void Awake()
    {
        intentResolver = GetComponent<CombatIntentResolver>();
        attackDatabase = GetComponent<AttackDatabase>();
        animator = GetComponentInChildren<Animator>();
        hitboxes = GetComponentsInChildren<Hitbox>(true);
        input = GetComponent<InputManager>();
        defensiveController = GetComponent<DefensiveController>();
    }

    void Update()
    {
        if (isAttacking)
            return;

        if (intentResolver != null &&
        intentResolver.HasBufferedIntent(out CombatIntent intent))
        {

            //Debug.Log($"{name} consumed intent");

            AttackData attack = attackDatabase.ResolveAttack(intent);
            if (attack != null)
            {
                intentResolver.ConsumeIntent();
                currentIntent = intent;
                PerformAttack(attack);
            }
        }

        if (isPlayerControlled)
        {
            HandleBlock();
        }

        

    }

    public void PerformAttack(AttackData attack)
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

    public void ForceStagger()
    {
        StopAllCoroutines();
        DisableHitboxes();

        isAttacking = false;
        currentExecution = null;

        
        animator.CrossFade("Front_Hit", 0.1f, 4);
    }

    public void DisableActions(float duration)
    {
        StartCoroutine(DisableRoutine(duration));
    }

    IEnumerator DisableRoutine(float duration)
    {
        isAttacking = true;
        yield return new WaitForSeconds(duration);
        isAttacking = false;
    }

    public bool TryForceAttack(AttackData attack)
    {
        if (isAttacking)
            return false;

        currentIntent = default; // no limb bias, no direction
        PerformAttack(attack);
        return true;
    }

    void HandleBlock()
    {
        if (input.block_Input && !wasBlocking)
        {
            defensiveController.StartBlock();
        }
        else if (!input.block_Input && wasBlocking)
        {
            defensiveController.EndBlock();
        }

        wasBlocking = input.block_Input;
    }






}
