using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyBrain))]
public class EnemyCombatController : MonoBehaviour
{
    EnemyBrain brain;
    EnemyPerception perception;

    CombatBrain combatBrain;
    CombatIntentResolver intentResolver;
    DefensiveController defensiveController;
    DodgeController dodgeController;
    InjuryEffects injury;

    [Header("Action Timing")]
    public Vector2 actionCooldownRange = new Vector2(0.7f, 1.1f);
    float nextActionTime;
    public Vector2 reactionDelayRange = new Vector2(0.15f, 0.35f);

    [Header("Boss / Stage Modifiers")]
    public float aggressionMultiplier = 1f;
    public float reactionSpeedMultiplier = 1f;
    public bool allowDodging = true;

    void Awake()
    {
        brain = GetComponent<EnemyBrain>();
        perception = GetComponent<EnemyPerception>();
        injury = GetComponent<InjuryEffects>();

        combatBrain = GetComponent<CombatBrain>();
        intentResolver = GetComponent<CombatIntentResolver>();
        defensiveController = GetComponent<DefensiveController>();
        dodgeController = GetComponent<DodgeController>();
    }

    void LateUpdate()
    {
        if (Time.time < nextActionTime)
            return;

        if (combatBrain.isAttacking)
            return;

        if (!pendingReaction)
        {
            pendingReaction = true;
            StartCoroutine(DelayedAction());
        }
    }

    bool pendingReaction;

    IEnumerator DelayedAction()
    {
        float delay = Random.Range(reactionDelayRange.x, reactionDelayRange.y);
        delay /= Mathf.Max(0.01f, reactionSpeedMultiplier);

        yield return new WaitForSeconds(delay);

        ExecuteStateAction();
        pendingReaction = false;
    }

    void ExecuteStateAction()
    {
        float hesitationChance = 0.15f / Mathf.Max(0.01f, aggressionMultiplier);

        if (Random.value < hesitationChance)
            return;

        switch (brain.CurrentState)
        {
            case EnemyState.Attack:
                TryAttack();
                break;

            case EnemyState.Block:
                if (brain.behavior.canBlock)
                    TryBlock();
                break;

            case EnemyState.Dodge:
                if (brain.behavior.canDodge)
                    TryDodge();
                break;
        }
    }

    void TryAttack()
    {
        if (!perception.PlayerInAttackRange)
            return;

        if (combatBrain == null || combatBrain.isAttacking)
            return;

        if (intentResolver == null)
            return;

        bool willAdjust = ShouldAdjustForAttack();

        CombatIntent intent = BuildEnemyIntent(willAdjust);

        Debug.Log($"Context: {intent.context}");
        Debug.Log($"Direction: {intent.direction}");
        AttackData attack = GetComponent<AttackDatabase>().ResolveAttack(intent);

        if (attack == null)
        {
            intent.context = AttackContext.Idle;
            intent.direction = AttackDirection.Neutral;
        }

        intentResolver.InjectIntent(intent);

        float cooldown = Random.Range(actionCooldownRange.x, actionCooldownRange.y);
        cooldown /= Mathf.Max(0.01f, aggressionMultiplier);

        nextActionTime = Time.time + cooldown;
    }

    bool ShouldAdjustForAttack()
    {
        if (!TryGetComponent<EnemyPerception>(out var perception))
            return false;

        Vector3 playerVel = Vector3.zero;

        if (perception.player.TryGetComponent<Rigidbody>(out var prb))
            playerVel = prb.linearVelocity;

        playerVel.y = 0f;

        return playerVel.magnitude > 0.2f;
    }

    CombatIntent BuildEnemyIntent(bool willAdjust)
    {
        CombatIntent intent = new CombatIntent();

        // Attack type
        intent.attackType = Random.value > 0.5f ? AttackType.Light : AttackType.Heavy;

        // Context based on movement state
        if (willAdjust)
        {
            intent.context = AttackContext.Moving;
        }
        else
        {
            intent.context = AttackContext.Idle;
        }

        // Direction based on positioning
        Vector3 playerVel = Vector3.zero;

        if (perception.player.TryGetComponent<Rigidbody>(out var prb))
            playerVel = prb.linearVelocity;

        playerVel.y = 0f;

        AttackDirection dir;

        // If player moving, attack into movement
        if (playerVel.magnitude > 0.2f)
        {
            float sideDot = Vector3.Dot(transform.right, playerVel.normalized);
            float forwardDot = Vector3.Dot(transform.forward, playerVel.normalized);

            if (Mathf.Abs(forwardDot) > Mathf.Abs(sideDot))
                dir = forwardDot > 0 ? AttackDirection.Forward : AttackDirection.Back;
            else
                dir = sideDot > 0 ? AttackDirection.Right : AttackDirection.Left;
        }
        else
        {
            // fallback to positional direction
            Vector3 toPlayer = perception.DirectionToPlayer();

            float sideDot = Vector3.Dot(transform.right, toPlayer);
            float forwardDot = Vector3.Dot(transform.forward, toPlayer);

            if (Mathf.Abs(forwardDot) > Mathf.Abs(sideDot))
                dir = forwardDot > 0 ? AttackDirection.Forward : AttackDirection.Back;
            else
                dir = sideDot > 0 ? AttackDirection.Right : AttackDirection.Left;
        }

        intent.direction = dir;

        // restrict attack direction when injured
        if (injury != null)
        {
            if (intent.direction == AttackDirection.Left && injury.leftArmDestroyed)
                intent.direction = AttackDirection.Right;

            if (intent.direction == AttackDirection.Right && injury.rightArmDestroyed)
                intent.direction = AttackDirection.Left;
        }


        intent.limbBias = LimbBias.Any;

        return intent;
    }

    void TryBlock()
    {
        if (defensiveController == null)
            return;

        if (injury != null && (injury.leftArmDestroyed || injury.rightArmDestroyed))
            return;

        defensiveController.StartBlock();

        StartCoroutine(BlockRoutine());
        nextActionTime = Time.time + 0.6f;
    }
    IEnumerator BlockRoutine()
    {
        yield return new WaitForSeconds(Random.Range(0.4f, 0.8f));
        defensiveController.EndBlock();
    }

    void TryDodge()
    {
        if (!allowDodging)
            return;

        if (dodgeController == null)
            return;

        if (combatBrain.isAttacking)
            return;

        if (injury != null && injury.legsDestroyed)
            return;

        if (defensiveController != null &&
            defensiveController.CurrentState == DefenseState.Blocking)
        {
            defensiveController.EndBlock();
        }

        dodgeController.TriggerAIDodge();

        nextActionTime = Time.time + 0.6f;
    }

    public void SetDodgingAllowed(bool value)
    {
        allowDodging = value;
    }

    public void SetAggressionMultiplier(float value)
    {
        aggressionMultiplier = Mathf.Max(0.01f, value);
    }

    public void SetReactionSpeedMultiplier(float value)
    {
        reactionSpeedMultiplier = Mathf.Max(0.01f, value);
    }

    public void SetActionCooldownRange(Vector2 newRange)
    {
        actionCooldownRange = newRange;
    }
}