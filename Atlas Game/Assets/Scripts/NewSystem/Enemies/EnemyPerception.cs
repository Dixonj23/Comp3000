using UnityEngine;

public class EnemyPerception : MonoBehaviour
{
    public Transform player;

    [Header("Ranges")]
    public float detectionRange = 15f;
    public float attackRange = 1.2f;
    public float closeRange = 1.0f;

    [Header("Vision")]
    public float fieldOfView = 140f;
    public LayerMask visionMask;

    public float DistanceToPlayer { get; private set; }
    public bool PlayerVisible { get; private set; }
    public bool PlayerInAttackRange { get; private set; }
    public bool PlayerTooClose { get; private set; }

    Vector3 directionToPlayer;

    void Update()
    {
        if (!player)
            return;

        UpdateDistances();
        UpdateVisibility();
    }

    void UpdateDistances()
    {
        directionToPlayer = player.position - transform.position;
        DistanceToPlayer = directionToPlayer.magnitude;

        PlayerInAttackRange = DistanceToPlayer <= attackRange;
        PlayerTooClose = DistanceToPlayer <= closeRange;
    }

    void UpdateVisibility()
    {
        if (DistanceToPlayer > detectionRange)
        {
            PlayerVisible = false;
            return;
        }

        float angle = Vector3.Angle(transform.forward, directionToPlayer);

        if (angle > fieldOfView * 0.5f)
        {
            PlayerVisible = false;
            return;
        }

        RaycastHit hit;

        if (Physics.Raycast(
            transform.position + Vector3.up * 1.5f,
            directionToPlayer.normalized,
            out hit,
            detectionRange,
            visionMask))
        {
            PlayerVisible = hit.transform == player;
        }
        else
        {
            PlayerVisible = false;
        }
    }

    public Vector3 DirectionToPlayer()
    {
        return directionToPlayer.normalized;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
