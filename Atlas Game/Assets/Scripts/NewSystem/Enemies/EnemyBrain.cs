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

    [Header("Spacing")]
    public float approachStartRange = 2.8f;
    public float approachStopRange = 2.0f;

    public int circleDirection = 1;

    float lastSeenTime;
    public float loseSightDelay = 1.2f;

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
        if (perception.PlayerVisible)
        {
            lastSeenTime = Time.time;
        }
        else if (Time.time - lastSeenTime > loseSightDelay)
        {
            SetState(EnemyState.Idle);
           // Debug.Log("Lost Player");
            return;
        }

        float dist = perception.DistanceToPlayer;

        // Hysteresis spacing logic
        if (CurrentState == EnemyState.Approach)
        {
            if (dist <= approachStopRange)
                SetState(EnemyState.Idle);

            return;
        }

        if (dist >= approachStartRange)
        {
            SetState(EnemyState.Approach);
            return;
        }

        ChooseCombatAction();

       // Debug.Log($"Dist: {dist} State: {CurrentState}");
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

        if (newState == EnemyState.Circle)
        {
            circleDirection = Random.value > 0.5f ? 1 : -1;
        }

        CurrentState = newState;
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 200, 20), "Enemy State: " + CurrentState);
    }
}