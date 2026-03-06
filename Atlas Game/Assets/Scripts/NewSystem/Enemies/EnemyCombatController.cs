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
        intentResolver.InjectIntent(intent);

        nextActionTime = Time.time + actionCooldown;
    }

    CombatIntent BuildEnemyIntent()
    {
        CombatIntent intent = new CombatIntent();

        intent.attackType = Random.value > 0.5f ? AttackType.Light : AttackType.Heavy;
        intent.context = AttackContext.Idle;
        intent.direction = AttackDirection.Neutral;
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

        dodgeController.TriggerAIDodge();

        nextActionTime = Time.time + 0.6f;
    }
}