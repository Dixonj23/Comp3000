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

    [SerializeField] float attackAdjustSpeed = 3.5f;
    [SerializeField] float attackAdjustDurationMultiplier = 0.75f;
    public bool usingAttackAdjustment;

    bool wasBlocking;

    [SerializeField] bool isPlayerControlled = false;
    [SerializeField] Transform orientation;

    [Header("Attack Collision")]
    [SerializeField] LayerMask attackMovementCollisionMask;
    [SerializeField] float attackMoveCheckRadius = 0.4f;
    [SerializeField] float attackMovePadding = 0.15f;
    [SerializeField] CapsuleCollider bodyCollider;
    [SerializeField] Rigidbody rb;

    void Awake()
    {
        intentResolver = GetComponent<CombatIntentResolver>();
        attackDatabase = GetComponent<AttackDatabase>();
        animator = GetComponentInChildren<Animator>();
        hitboxes = GetComponentsInChildren<Hitbox>(true);
        input = GetComponent<InputManager>();
        defensiveController = GetComponent<DefensiveController>();

        rb = GetComponent<Rigidbody>();

        if (bodyCollider == null)
            bodyCollider = GetComponentInChildren<CapsuleCollider>();
    }

    void Update()
    {

        if (isAttacking)
            return;

        if (animator.GetBool("moveLock"))
        {
            return;
        }

        if (intentResolver != null &&
        intentResolver.HasBufferedIntent(out CombatIntent intent))
        {

            //Debug.Log($"{name} consumed intent");

            AttackData attack = attackDatabase.ResolveAttack(intent);
            if (attack != null && !defensiveController.isBlocking)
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

            HandleAttackAdjustment();

            ApplyAttackMovement();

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

    bool TryGetSafeMove(Vector3 direction, float distance, out Vector3 safeMove)
    {
        safeMove = Vector3.zero;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return false;

        direction.Normalize();

        Vector3 start = bodyCollider != null
            ? bodyCollider.bounds.center
            : transform.position + Vector3.up;

        if (Physics.SphereCast(
            start,
            attackMoveCheckRadius,
            direction,
            out RaycastHit hit,
            distance + attackMovePadding,
            attackMovementCollisionMask,
            QueryTriggerInteraction.Ignore))
        {
            float allowedDistance = Mathf.Max(hit.distance - attackMovePadding, 0f);

            if (allowedDistance <= 0.01f)
                return false;

            safeMove = direction * allowedDistance;
            return true;
        }

        safeMove = direction * distance;
        return true;
    }

    void ApplyAttackMovement()
    {
        if (currentExecution == null)
            return;

        var attack = currentExecution.attack;

        if (attackTimer > attack.attackDuration * 0.4f)
            return;

        Vector3 moveDirection =
            orientation.forward * attack.forwardMovement +
            orientation.right * attack.lateralMovement;

        moveDirection.y = 0f;

        if (moveDirection.sqrMagnitude < 0.001f)
            return;

        float stepDistance = moveDirection.magnitude * 4f * Time.deltaTime;

        if (!TryGetSafeMove(moveDirection.normalized, stepDistance, out Vector3 safeMove))
            return;

        if (rb != null)
            rb.MovePosition(rb.position + safeMove);
        else
            transform.position += safeMove;
    }

    void HandleAttackAdjustment()
    {
        // only enemies should adjust
        if (isPlayerControlled)
            return;

        // only before hit connects
        if (attackTimer > currentExecution.attack.hitStartTime * 0.6f)
            return;

        if (!TryGetComponent<Rigidbody>(out var rb))
            return;

        if (!TryGetComponent<EnemyPerception>(out var perception))
            return;
        
        usingAttackAdjustment = true;

        Vector3 move = GetAttackAdjustmentDirection(perception);

        if (attackTimer > currentExecution.attack.hitStartTime * attackAdjustDurationMultiplier)
            return;

        float distFactor = Mathf.Clamp01(perception.DistanceToPlayer / perception.attackRange);
        float forwardBias = Vector3.Dot(move, transform.forward) > 0 ? 0.7f : 1f;

        float stepDistance =
            attackAdjustSpeed *
            forwardBias *
            (0.6f + distFactor) *
            Time.deltaTime;

        if (TryGetSafeMove(move, stepDistance, out Vector3 safeMove))
        {
            rb.MovePosition(rb.position + safeMove);
        }

        UpdateAdjustmentAnimator(move);
    }

    Vector3 GetAttackAdjustmentDirection(EnemyPerception perception)
    {
        Vector3 playerVel = Vector3.zero;

        if (perception.player.TryGetComponent<Rigidbody>(out var prb))
            playerVel = prb.linearVelocity;

        playerVel.y = 0f;

        // If player moving sideways, intercept
        if (playerVel.magnitude > 0.2f)
        {
            float sideDot = Vector3.Dot(transform.right, playerVel.normalized);

            if (Mathf.Abs(sideDot) > 0.25f)
                return transform.right * Mathf.Sign(sideDot);
        }

        // otherwise, step forwards
        return transform.forward;
    }

    void UpdateAdjustmentAnimator(Vector3 move)
    {
        if (animator == null)
            return;

        Vector3 local = transform.InverseTransformDirection(move);

        float h = Mathf.Clamp(local.x, -1f, 1f);
        float v = Mathf.Clamp(local.z, -1f, 1f);

        GetComponent<AnimatorManager>()
            ?.UpdateAnimatorValues(h, v, false);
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
        usingAttackAdjustment = false;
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
