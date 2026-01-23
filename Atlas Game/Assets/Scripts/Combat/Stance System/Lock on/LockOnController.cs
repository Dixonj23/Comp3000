using UnityEngine;
using Unity.Cinemachine;

public class LockOnController : MonoBehaviour
{
    [Header("Settings")]
    public float lockRange = 12f;
    public float breakRange = 15f;
    public LayerMask targetLayers;

    [Header("References")]
    public Transform cameraTransform;
    public Transform facingTransform;

    public Transform CurrentTarget { get; private set; }
    public CinemachineTargetGroup targetGroup;
    public Transform playerRoot;
    Transform currentEnemy;

    public bool IsLockedOn => CurrentTarget != null;

    void Update()
    {
        if (CurrentTarget)
        {
            float dist = Vector3.Distance(transform.position, CurrentTarget.position);
            if (dist > breakRange)
                ClearTarget();
        }
    }

    public void ToggleLock()
    {
        if (CurrentTarget)
        {
            ClearTarget();
            return;
        }

        FindTarget();
    }

    void FindTarget()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            lockRange,
            targetLayers,
            QueryTriggerInteraction.Ignore
        );

        Transform best = null;
        float bestScore = float.MaxValue;

        foreach (var hit in hits)
        {
            Vector3 to = hit.transform.position - transform.position;
            to.y = 0f;

            float dist = to.magnitude;
            float angle = Vector3.Angle(cameraTransform.forward, to.normalized);

            // Prefer targets in front of camera
            float score = dist + angle * 0.2f;

            if (score < bestScore)
            {
                bestScore = score;
                best = hit.transform.root;
            }
        }

        if (best)
            CurrentTarget = best;
            AddTargetGroupMembers(CurrentTarget);
    }

    void ClearTarget()
    {
        CurrentTarget = null;
        ClearTargetGroupMembers();
    }

    public void UpdateFacing(float turnSpeed = 12f)
    {
        if (!CurrentTarget || !facingTransform)
            return;

        Vector3 dir = CurrentTarget.position - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.01f)
            return;

        Quaternion look = Quaternion.LookRotation(dir);
        facingTransform.rotation = Quaternion.Slerp(
            facingTransform.rotation,
            look,
            Time.deltaTime * turnSpeed
        );
    }

    void AddTargetGroupMembers(Transform enemy)
    {
        if (!targetGroup || !playerRoot)
            return;

        // Ensure player is always present
        if (targetGroup.FindMember(playerRoot) < 0)
        {
            targetGroup.AddMember(playerRoot, 1.4f, 0.5f);
        }

        // Remove old enemy if present
        if (currentEnemy != null)
        {
            targetGroup.RemoveMember(currentEnemy);
        }

        // Add new enemy
        currentEnemy = enemy;
        targetGroup.AddMember(enemy, 1.0f, 0.5f);
    }

    void ClearTargetGroupMembers()
    {
        if (!targetGroup)
            return;

        if (currentEnemy != null)
        {
            targetGroup.RemoveMember(currentEnemy);
            currentEnemy = null;
        }
    }

}
