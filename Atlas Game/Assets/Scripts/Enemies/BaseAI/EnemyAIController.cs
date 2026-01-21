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

    [Header("Decision")]
    public float decisionInterval = 0.35f;
    [Range(0f, 1f)] public float empowerChance = 0.15f;
    [Range(0f, 1f)] public float dodgeChance = 0.15f;
    [Range(0f, 1f)] public float blockChance = 0.20f;

    [Header("Reaction")]
    public float reactionDelay = 0.2f; // lower = harder
    float reactionTimer;

    [Header("Pressure")]
    public float pressureAttackDelay = 0.1f; // extra aggression
    float pressureTimer;

    [Header("Strafing")]
    public bool strafeInCombat = true;
    public float strafeDuration = 0.6f;
    public float strafePause = 0.8f;

    float strafeTimer;
    bool isStrafing;
    float strafeDir = 1f;

    State state = State.Idle;
    float decisionTimer;

    bool isPerformingCombo;
    Coroutine comboRoutine;

    // References
    EnemyLocomotion locomotion;
    PlayerCombatController combatInputs;
    CombatController combat;
    DodgeController dodge;
    BlockParryController block;
    CombatResourceController resource;
    Animator animator;

    //attack tokens
    AttackTokenManager tokenManager;
    bool hasAttackToken;


    void Awake()
    {
        locomotion = GetComponent<EnemyLocomotion>();
        combatInputs = GetComponent<PlayerCombatController>();
        combat = GetComponent<CombatController>();
        dodge = GetComponent<DodgeController>();
        block = GetComponent<BlockParryController>();
        resource = GetComponent<CombatResourceController>();
        animator = GetComponentInChildren<Animator>();
        tokenManager = FindAnyObjectByType<AttackTokenManager>();
    }

    bool PlayerIsAttacking()
    {
        CombatController playerCombat =
            target.GetComponent<CombatController>();

        return playerCombat != null && playerCombat.IsAttacking;
    }

    bool PlayerIsVulnerable(float dist)
    {
        if (dist > attackDistance)
            return false;

        CombatController playerCombat =
            target.GetComponent<CombatController>();

        DodgeController playerDodge =
            target.GetComponent<DodgeController>();

        BlockParryController playerBlock =
            target.GetComponent<BlockParryController>();

        if (playerCombat != null && playerCombat.IsAttacking)
            return false;

        if (playerDodge != null && playerDodge.IsMovementLocked)
            return false;

        if (playerBlock != null && playerBlock.isBlocking)
            return false;

        return true;
    }


    void Update()
    {
        if (!target) return;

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

                if (combat.IsAttacking || isPerformingCombo)
                    return;

                decisionTimer -= Time.deltaTime;
                if (decisionTimer <= 0f)
                {
                    decisionTimer = decisionInterval;
                    Decide(dist);
                }
                break;
        }
    }

    void EnterEngage()
    {
        state = State.Engage;
        decisionTimer = Random.Range(0.05f, decisionInterval);
        isStrafing = false;
        strafeTimer = Random.Range(0.2f, strafePause);
        strafeDir = Random.value < 0.5f ? -1f : 1f;
    }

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

    void Decide(float dist)
    {
        //reaction timing gate
        reactionTimer -= Time.deltaTime;
        if (reactionTimer > 0f)
            return;

        reactionTimer = reactionDelay;

        //Count down pressure window
        if (pressureTimer > 0f)
            pressureTimer -= Time.deltaTime;

        //Player attacking ? defend
        if (PlayerIsAttacking())
        {
            ReactToPlayerAttack(dist);
            return;
        }

        //Punish vulnerability
        if (PlayerIsVulnerable(dist))
        {
            StartCombo();
            return;
        }

        //Pressure attacks 
        if (dist <= attackDistance && pressureTimer <= 0f)
        {
            StartCombo();
            return;
        }

        //Reposition
        locomotion.MoveToTarget(target);
    }


    void StartCombo()
    {
        if (isPerformingCombo || combat.IsAttacking)
            return;

        if (tokenManager != null && !hasAttackToken)
        {
            if (!tokenManager.TryAcquire(this))
                return;

            hasAttackToken = true;
        }

        comboRoutine = StartCoroutine(PerformCombo());

    }

    IEnumerator PerformCombo()
    {
        isPerformingCombo = true;

        // Example combo: Light ? Light ? Heavy
        CombatInput[] combo =
        {
            CombatInput.Light,
            CombatInput.Light,
            CombatInput.Heavy
        };

        for (int i = 0; i < combo.Length; i++)
        {
            while (combat.IsAttacking)
                yield return null;

            combatInputs.HandleInput(combo[i]);

            // Wait until attack actually starts
            while (!combat.IsAttacking)
                yield return null;

            // Wait until attack finishes
            while (combat.IsAttacking)
                yield return null;

            // Small delay to stay inside combo timeout
            yield return new WaitForSeconds(0.1f);
        }

        isPerformingCombo = false;

        if (hasAttackToken && tokenManager != null)
        {
            tokenManager.Release(this);
            hasAttackToken = false;
        }
    }

    void ReactToPlayerAttack(float dist)
    {
        // Too close ? dodge
        if (dist < attackDistance * 0.8f && dodge != null && dodge.canDodge)
        {
            dodge.StartDodge(Vector2.down);
            pressureTimer = pressureAttackDelay;

            return;
        }

        // Mid range ? block
        if (block != null && block.canBlock)
        {
            block.StartBlock();
            Invoke(nameof(StopBlockSafe), 0.3f);
            pressureTimer = pressureAttackDelay;
            return;
        }

        // Fallback ? reposition
        locomotion.MoveToTarget(target);
    }

    void StopBlockSafe()
    {
        if (block != null)
            block.EndBlock();
    }

    public void OnAttackTokenRevoked()
    {
        // Stop attacking gracefully
        if (isPerformingCombo)
            StopAllCoroutines();

        isPerformingCombo = false;
    }

}
