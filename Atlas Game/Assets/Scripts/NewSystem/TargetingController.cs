using UnityEngine;

public class TargetingController : MonoBehaviour
{
    public LimbType selectedLimb = LimbType.Head;

    [Header("Slowdown")]
    [Range(0.2f, 1f)] public float slowTimeScale = 0.65f;
    public float stickDeadzone = 0.35f;

    bool targetingActive;
    Vector2 directionInput;

    float defaultFixedDelta;

    void Awake()
    {
        defaultFixedDelta = Time.fixedDeltaTime;
    }

    void Update()
    {
        Time.timeScale = targetingActive ? slowTimeScale : 1f;
        Time.fixedDeltaTime = defaultFixedDelta * Time.timeScale;

        if (!targetingActive) return;

        if (directionInput.magnitude < stickDeadzone) return;

        if (Mathf.Abs(directionInput.y) > Mathf.Abs(directionInput.x))
            selectedLimb = directionInput.y > 0 ? LimbType.Head : LimbType.Legs;
        else
            selectedLimb = directionInput.x > 0 ? LimbType.RightArm : LimbType.LeftArm;

        print(selectedLimb);
    }

    // === INPUT CALLBACKS ===
    public void OnTargetModifier(bool active)
    {
        targetingActive = active;
        if (!active)
            directionInput = Vector2.zero;
    }

    public void OnTargetDirection(Vector2 dir)
    {
        directionInput = dir;
    }
}
