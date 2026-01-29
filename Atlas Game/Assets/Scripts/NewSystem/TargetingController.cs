using Unity.Cinemachine;
using UnityEngine;

public enum TargetDirection
{
    None,
    Top,        // Head / Torso
    TopLeft,    // Left Arm
    TopRight,   // Right Arm
    BottomLeft, // Left Leg
    BottomRight // Right Leg
}

public class TargetingController : MonoBehaviour
{
    public TargetingUI targetingUI;
    public bool IsTargeting { get; private set; }
    public TargetDirection CurrentDirection { get; private set; }
    public TargetDirection ConfirmedDirection { get; private set; }


    Vector2 accumulatedMouseDelta;
    public float lockRange = 30f;

    public BodyHealth CurrentTarget { get; private set; }
    IntentSlowdown slowdown;

    [Header("Tuning")]
    public float directionThreshold = 30f; // pixels

    [Header("Camera")]
    public CinemachineCamera lockOnCam;
    public Transform lockOnLookAt; // empty transform

    private void Awake()
    {
        slowdown = FindAnyObjectByType<IntentSlowdown>();
    }

    public void BeginTargeting()
    {
        IsTargeting = true;
        accumulatedMouseDelta = Vector2.zero;
        CurrentDirection = TargetDirection.None;
        ConfirmedDirection = TargetDirection.None;

        AcquireTarget();
        slowdown?.EnableSlowdown();

        targetingUI.Show(IsTargeting);
        
    }

    private void Update()
    {
        targetingUI.dir = CurrentDirection;

        if (CurrentTarget != null)
        {
            lockOnLookAt.position =
            CurrentTarget.transform.position + Vector3.up * 1.2f;
        };
    }



    public void EndTargeting()
    {
        IsTargeting = false;
        accumulatedMouseDelta = Vector2.zero;
        lockOnLookAt.localPosition = new Vector3(1, 1, 1.5f);
        slowdown?.DisableSlowdown();
    }


    public void UpdateTargeting(Vector2 mouseDelta)
    {
        if (!IsTargeting)
            return;

        //Debug.Log(CurrentDirection);

        accumulatedMouseDelta += mouseDelta;

        if (accumulatedMouseDelta.magnitude < directionThreshold)
        {
            CurrentDirection = TargetDirection.None;
            return;
        }

        float angle = Mathf.Atan2(
            accumulatedMouseDelta.y,
            accumulatedMouseDelta.x
        ) * Mathf.Rad2Deg;

        angle = (angle + 360f) % 360f;

        // TOP (Head / Torso)
        if (angle > 60f && angle <= 120f)
            CurrentDirection = TargetDirection.Top;

        // TOP RIGHT (Right Arm)
        else if (angle > 0f && angle <= 60f)
            CurrentDirection = TargetDirection.TopRight;

        // BOTTOM RIGHT (Right Leg)
        else if (angle > 300f || angle <= 0f)
            CurrentDirection = TargetDirection.BottomRight;

        // BOTTOM LEFT (Left Leg)
        else if (angle > 180f && angle <= 240f)
            CurrentDirection = TargetDirection.BottomLeft;

        // TOP LEFT (Left Arm)
        else if (angle > 120f && angle <= 180f)
            CurrentDirection = TargetDirection.TopLeft;

        if (CurrentDirection != TargetDirection.None)
        {
            ConfirmedDirection = CurrentDirection;
        }

    }


    public string GetTargetSectionId(BodyHealth target)
    {
        switch (CurrentDirection)
        {
            case TargetDirection.Top:
                return target.sections.ContainsKey("Head") ? "Head" : "Torso";

            case TargetDirection.TopLeft:
                return "LeftArm";

            case TargetDirection.TopRight:
                return "RightArm";

            case TargetDirection.BottomLeft:
                return "LeftLeg";

            case TargetDirection.BottomRight:
                return "RightLeg";

            default:
                return "Torso";
        }
    }

    public void AcquireTarget()
    {
        float bestScore = float.MinValue;
        BodyHealth bestTarget = null;

        foreach (var candidate in FindObjectsByType<BodyHealth>(FindObjectsSortMode.None))
        {
            if (candidate.gameObject == gameObject)
                continue;

            if (candidate.transform.root == transform.root)
                continue;

            if (!candidate.CompareTag("Enemy"))
                continue;

            Debug.Log($"Found candidate: {candidate.name}");

            Vector3 toTarget = candidate.transform.position - transform.position;
            float distance = toTarget.magnitude;

            if (distance > lockRange)
                continue;

            Vector3 dir = toTarget.normalized;
            float dot = Vector3.Dot(Camera.main.transform.forward, dir);


            // Prefer closer + more centered targets
            float score = dot * 2f - distance * 0.1f;

            if (score > bestScore)
            {
                bestScore = score;
                bestTarget = candidate;
                Debug.Log($"Locking target: {bestTarget.name}");
            }
        }

        if (bestTarget == null)
            Debug.Log("No valid target found");

        CurrentTarget = bestTarget;

    }


}
