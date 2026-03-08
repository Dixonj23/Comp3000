using System.Collections;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.PlacematContainer;

[RequireComponent(typeof(Rigidbody))]
public class EnemyLocomotion : MonoBehaviour
{
    EnemyBrain brain;
    EnemyPerception perception;
    AnimatorManager animatorManager;

    Rigidbody rb;

    bool inCombat;
    float lastSeenTime;
    public float combatMemoryDuration = 2f;

    int circleDirection = 1;

    public float moveSpeed = 3f;
    public float rotationSpeed = 4f;
    public float circleSpeed = 2f;

    Transform player;

    void Awake()
    {
        brain = GetComponent<EnemyBrain>();
        perception = GetComponent<EnemyPerception>();
        rb = GetComponent<Rigidbody>();
        animatorManager = GetComponent<AnimatorManager>();

        player = perception.player;
    }

    void FixedUpdate()
    {
        if (!player)
            return;

        HandleCombatMode();

        FacePlayer();

        float horizontal = 0f;
        float vertical = 0f;

        switch (brain.CurrentState)
        {
            case EnemyState.Approach:
                MoveTowardPlayer();
                vertical = 1f;
                break;

            case EnemyState.Circle:
                circleDirection = Random.value > 0.5f ? 1 : -1;
                CirclePlayer();
                horizontal = 1f;
                break;

            case EnemyState.Retreat:
                MoveAwayFromPlayer();
                vertical = -1f;
                break;

            case EnemyState.Attack:
            case EnemyState.Block:
            case EnemyState.Dodge:
            default:
                StopMovement();
                break;
        }

        if (animatorManager != null)
        {
            if (inCombat)
                animatorManager.UpdateAnimatorValues(horizontal, vertical, false);
            else
                animatorManager.UpdateAnimatorValues(0, Mathf.Abs(vertical), false);
        }
    }

    void HandleCombatMode()
    {
        if (perception.PlayerVisible)
            lastSeenTime = Time.time;

        bool shouldBeInCombat =
            Time.time - lastSeenTime <= combatMemoryDuration;

        if (shouldBeInCombat == inCombat)
            return;

        inCombat = shouldBeInCombat;

        if (animatorManager != null)
            StartCoroutine(EnterCombatDelay());
    }

    IEnumerator EnterCombatDelay()
    {
        StopMovement();
        yield return new WaitForSeconds(0.2f);
        animatorManager.animator.SetBool("isInCombat", true);
    }

    void FacePlayer()
    {

        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime
        );
    }

    void MoveTowardPlayer()
    {
        Vector3 direction = perception.DirectionToPlayer();
        direction.y = 0;

        rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
    }

    void MoveAwayFromPlayer()
    {
        Vector3 direction = -perception.DirectionToPlayer();
        direction.y = 0;

        rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
    }

    void CirclePlayer()
    {
        Vector3 dir = perception.DirectionToPlayer();

        Vector3 strafe =
            Vector3.Cross(Vector3.up, dir).normalized *
            brain.circleDirection;

        rb.MovePosition(rb.position + strafe * circleSpeed * Time.fixedDeltaTime);
    }

    void StopMovement()
    {
        if (animatorManager != null)
            animatorManager.UpdateAnimatorValues(0, 0, false);
    }
}