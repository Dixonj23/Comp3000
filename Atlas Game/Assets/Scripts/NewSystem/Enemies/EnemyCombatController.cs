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

    public float actionCooldown = 0.4f;
    float nextActionTime;

    void Awake()
    {
        brain = GetComponent<EnemyBrain>();
        perception = GetComponent<EnemyPerception>();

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

        switch (brain.CurrentState)
        {
            case EnemyState.Attack:
                TryAttack();
                break;

            case EnemyState.Block:
                TryBlock();
                break;

            case EnemyState.Dodge:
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

        CombatIntent intent = BuildEnemyIntent();
        AttackData attack = GetComponent<AttackDatabase>().ResolveAttack(intent);

        if (attack == null)
        {
            intent.context = AttackContext.Idle;
            intent.direction = AttackDirection.Neutral;
        }

        intentResolver.InjectIntent(intent);

        nextActionTime = Time.time + actionCooldown;
    }

    CombatIntent BuildEnemyIntent()
    {
        CombatIntent intent = new CombatIntent();

        // Attack type
        intent.attackType = Random.value > 0.5f ? AttackType.Light : AttackType.Heavy;

        // Context based on movement state
        if (brain.CurrentState == EnemyState.Approach || brain.CurrentState == EnemyState.Circle)
            intent.context = AttackContext.Moving;
        else
            intent.context = AttackContext.Idle;

        // Direction based on positioning
        float sideDot = Vector3.Dot(
            transform.right,
            perception.DirectionToPlayer()
        );

        if (Mathf.Abs(sideDot) < 0.3f)
            intent.direction = AttackDirection.Forward;
        else
            intent.direction = sideDot > 0 ? AttackDirection.Right : AttackDirection.Left;

        intent.limbBias = LimbBias.Any;

        return intent;
    }

    void TryBlock()
    {
        if (defensiveController == null)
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
        if (dodgeController == null)
            return;

        if (combatBrain.isAttacking)
            return;

        //stop blocking before dodge
        if (defensiveController != null &&
            defensiveController.CurrentState == DefenseState.Blocking)
        {
            defensiveController.EndBlock();
        }

        dodgeController.TriggerAIDodge();

        nextActionTime = Time.time + 0.6f;
    }
}