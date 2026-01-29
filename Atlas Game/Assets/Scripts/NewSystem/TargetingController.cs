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
    public bool IsTargeting { get; private set; }
    public TargetDirection CurrentDirection { get; private set; }

    Vector2 accumulatedMouseDelta;



    [Header("Tuning")]
    public float directionThreshold = 30f; // pixels

    public void BeginTargeting()
    {
        IsTargeting = true;
        accumulatedMouseDelta = Vector2.zero;
        CurrentDirection = TargetDirection.None;

    }

    public void EndTargeting()
    {
        IsTargeting = false;
        accumulatedMouseDelta = Vector2.zero;
    }


    public void UpdateTargeting(Vector2 mouseDelta)
    {
        if (!IsTargeting)
            return;

        Debug.Log(CurrentDirection);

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


}
