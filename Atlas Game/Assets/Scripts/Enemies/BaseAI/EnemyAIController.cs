using UnityEngine;
using System.Collections;

public class EnemyAIController : MonoBehaviour
{
    public enum State { Idle, Engage, Combat }

    [Header("Target")]
    public Transform target;

    [Header("Ranges")]
    public float engageDistance = 6f;
    public float attackDistance = 2.0f;

    [Header("Reaction")]
    public float reactionDelay = 0.2f;
    float reactionTimer;

    [Header("Pressure")]
    public float pressureAttackDelay = 0.1f;
    float pressureTimer;

    [Header("Strafing")]
    public bool strafeInCombat = true;
    public float strafeDuration = 0.6f;
    public float strafePause = 0.8f;

    float strafeTimer;
    bool isStrafing;
    float strafeDir = 1f;

    State state = State.Idle;

    // Attack token system
    AttackTokenManager tokenManager;
    bool hasAttackToken;

    // References
    EnemyLocomotion locomotion;
    CombatController combat;
    DodgeController dodge;
    BlockParryController block;
    Animator animator;

    bool isAttackingSequence;
    Coroutine attackRoutine;

    void Awake()
    {
        locomotion = GetComponent<EnemyLocomotion>();
        combat = GetComponent<CombatController>();
        dodge = GetComponent<DodgeController>();
        block = GetComponent<BlockParryController>();
        animator = GetComponentInChildren<Animator>();
        tokenManager = FindAnyObjectByType<AttackTokenManager>();
    }

    void Update()
    {
        if (!target)
            return;

        float dist = Vector3.Distance(transform.position, target.position);

        switch (state)
        {
            case State.Idle:
                if (dist <= engageDistance)
                    EnterEngage();
                break;

            case State.Engage:
                animator.SetBool("isInCombat", true);
                locomotion.MoveToTarget(target);

                if (dist <= attackDistance)
                    state = State.Combat;
                break;

            case State.Combat:
                animator.SetBool("isInCombat", true);

                HandleMovement(dist);

                if (combat.IsAttacking || isAttackingSequence)
                    return;

                Decide(dist);
                break;
        }
    }

    void EnterEngage()
    {
        state = State.Engage;
        reactionTimer = reactionDelay;
        isStrafing = false;
        strafeTimer = Random.Range(0.2f, strafePause);
        strafeDir = Random.value < 0.5f ? -1f : 1f;
    }

    // DECISION MAKING
    void Decide(float dist)
    {
        reactionTimer -= Time.deltaTime;
        if (reactionTimer > 0f)
            return;

        reactionTimer = reactionDelay;

        if (pressureTimer > 0f)
            pressureTimer -= Time.deltaTime;

        if (PlayerIsAttacking())
        {
            ReactToPlayerAttack(dist);
            return;
        }

        if (PlayerIsVulnerable(dist))
        {
            TryAttack();
            return;
        }

        if (dist <= attackDistance && pressureTimer <= 0f)
        {
            TryAttack();
            return;
        }

        locomotion.MoveToTarget(target);
    }


    // ATTACKING

    void TryAttack()
    {
        if (combat.IsAttacking || isAttackingSequence)
            return;

        if (tokenManager != null && !hasAttackToken)
        {
            if (!tokenManager.TryAcquire(this))
                return;

            hasAttackToken = true;
        }

        attackRoutine = StartCoroutine(AttackSequence());
    }

    IEnumerator AttackSequence()
    {
        isAttackingSequence = true;

        // Simple stance-driven sequence
        CombatInput[] sequence =
        {
            CombatInput.Light,
            CombatInput.Light,
            CombatInput.Heavy
        };

        for (int i = 0; i < sequence.Length; i++)
        {
            while (combat.IsAttacking)
                yield return null;

            combat.ReceiveCombatIntent(sequence[i]);

            while (!combat.IsAttacking)
                yield return null;

            while (combat.IsAttacking)
                yield return null;

            yield return new WaitForSeconds(0.1f);
        }

        isAttackingSequence = false;

        if (hasAttackToken && tokenManager != null)
        {
            tokenManager.Release(this);
            hasAttackToken = false;
        }
    }

    // REACTIONS
    void ReactToPlayerAttack(float dist)
    {
        if (dist < attackDistance * 0.8f && dodge != null && dodge.canDodge)
        {
            dodge.StartDodge(Vector2.down);
            pressureTimer = pressureAttackDelay;
            return;
        }

        if (block != null && block.canBlock)
        {
            block.StartBlock();
            Invoke(nameof(StopBlockSafe), 0.3f);
            pressureTimer = pressureAttackDelay;
            return;
        }

        locomotion.MoveToTarget(target);
    }

    void StopBlockSafe()
    {
        if (block != null)
            block.EndBlock();
    }

    // PLAYER QUERIES
    bool PlayerIsAttacking()
    {
        CombatController playerCombat = target.GetComponent<CombatController>();
        return playerCombat != null && playerCombat.IsAttacking;
    }

    bool PlayerIsVulnerable(float dist)
    {
        if (dist > attackDistance)
            return false;

        CombatController playerCombat = target.GetComponent<CombatController>();
        DodgeController playerDodge = target.GetComponent<DodgeController>();
        BlockParryController playerBlock = target.GetComponent<BlockParryController>();

        if (playerCombat != null && playerCombat.IsAttacking)
            return false;

        if (playerDodge != null && playerDodge.IsMovementLocked)
            return false;

        if (playerBlock != null && playerBlock.isBlocking)
            return false;

        return true;
    }

    // TOKEN CALLBACK
    public void OnAttackTokenRevoked()
    {
        if (isAttackingSequence)
            StopAllCoroutines();

        isAttackingSequence = false;
        hasAttackToken = false;
    }


    // MOVEMENT
    void HandleMovement(float dist)
    {
        if (!strafeInCombat)
        {
            if (dist > attackDistance)
                locomotion.MoveToTarget(target);
            return;
        }

        strafeTimer -= Time.deltaTime;

        if (isStrafing)
        {
            locomotion.StrafeAroundTarget(target, strafeDir);

            if (strafeTimer <= 0f)
            {
                isStrafing = false;
                strafeTimer = Random.Range(0.3f, strafePause);
            }
        }
        else
        {
            locomotion.MoveToTarget(target);

            if (strafeTimer <= 0f)
            {
                isStrafing = true;
                strafeDir *= -1f;
                strafeTimer = Random.Range(0.2f, strafeDuration);
            }
        }
    }
}
