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
    EnemyCombatAwareness awareness;

    public EnemyBehaviorProfile behavior;
    public EnemyState CurrentState { get; set; }

    [Header("Decision Timing")]
    public float decisionInterval = 0.45f;

    float nextDecisionTime;

    [Header("Spacing")]
    public float approachStartRange = 2.8f;
    public float approachStopRange = 2.0f;

    public int circleDirection = 1;

    float lastSeenTime;
    public float loseSightDelay = 1.2f;

    void Awake()
    {
        awareness = GetComponent<EnemyCombatAwareness>();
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

        //rushdown logic
        if (behavior != null && behavior.alwaysApproach)
        {
            if (dist <= perception.attackRange)
                SetState(EnemyState.Attack);
            else
                SetState(EnemyState.Approach);

            return;
        }

        // spacing logic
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
        if (awareness == null)
            return;

        // player Attacking = defensive reaction
        if (awareness.PlayerAttacking)
        {
            float roll = Random.value;

            if (roll < 0.6f)
                SetState(EnemyState.Dodge);
            else
                SetState(EnemyState.Block);

            return;
        }

        // player Blocking = punish
        if (awareness.PlayerBlocking)
        {
            SetState(EnemyState.Attack);
            return;
        }

        // player Vulnerable = punish fast
        if (awareness.PlayerVulnerable)
        {
            SetState(EnemyState.Attack);
            return;
        }

        // otherwise normal behavior
        float r = Random.value;

        if (r < 0.5f)
            SetState(EnemyState.Attack);
        else if (r < 0.75f)
            if (behavior.canStrafe)
                SetState(EnemyState.Circle);
            else
                SetState(EnemyState.Approach);
        else
            SetState(EnemyState.Block);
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

    /*
    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 200, 20), "Enemy State: " + CurrentState);
    }
    */
}