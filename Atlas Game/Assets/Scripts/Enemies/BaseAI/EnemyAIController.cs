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

    // References
    EnemyLocomotion locomotion;
    Animator animator;

    bool isAttackingSequence;
    Coroutine attackRoutine;

    void Awake()
    {
        locomotion = GetComponent<EnemyLocomotion>();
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

        

        locomotion.MoveToTarget(target);
    }






    // TOKEN CALLBACK
    public void OnAttackTokenRevoked()
    {
        if (isAttackingSequence)
            StopAllCoroutines();

        isAttackingSequence = false;
        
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
