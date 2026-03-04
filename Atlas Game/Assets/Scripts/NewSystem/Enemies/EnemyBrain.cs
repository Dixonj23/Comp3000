using UnityEngine;

public enum EnemyState
{
    Idle,
    Approach,
    Circle,
    Attack,
    Block,
    Dodge,
    Retreat
}

[RequireComponent(typeof(EnemyPerception))]
public class EnemyBrain : MonoBehaviour
{
    EnemyPerception perception;

    public EnemyState CurrentState { get; private set; }

    [Header("Decision Timing")]
    public float decisionInterval = 0.25f;

    float nextDecisionTime;

    void Awake()
    {
        perception = GetComponent<EnemyPerception>();
    }

    void Update()
    {
        if (Time.time >= nextDecisionTime)
        {
            EvaluateState();
            nextDecisionTime = Time.time + decisionInterval;
        }
    }

    void EvaluateState()
    {
        if (!perception.PlayerVisible)
        {
            SetState(EnemyState.Idle);
            return;
        }

        if (!perception.PlayerInAttackRange)
        {
            SetState(EnemyState.Approach);
            return;
        }

        if (perception.PlayerTooClose)
        {
            SetState(EnemyState.Retreat);
            return;
        }

        ChooseCombatAction();
    }

    void ChooseCombatAction()
    {
        float roll = Random.value;

        if (roll < 0.55f)
        {
            SetState(EnemyState.Attack);
        }
        else if (roll < 0.75f)
        {
            SetState(EnemyState.Circle);
        }
        else if (roll < 0.9f)
        {
            SetState(EnemyState.Block);
        }
        else
        {
            SetState(EnemyState.Dodge);
        }
    }

    void SetState(EnemyState newState)
    {
        if (CurrentState == newState)
            return;

        CurrentState = newState;
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 200, 20), "Enemy State: " + CurrentState);
    }
}