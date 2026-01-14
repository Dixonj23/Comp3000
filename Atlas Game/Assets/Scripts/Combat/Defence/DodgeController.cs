using UnityEngine;

public enum DodgeResult
{
    None,
    Dodged,
    PerfectDodged
}

public class DodgeController : MonoBehaviour
{
    [Header("Settings")]
    public bool canDodge = true;

    [Header("Data")]
    [SerializeField] DodgeProfile dodgeProfile;

    [Header("Animation")]
    [SerializeField] Animator animator;
    [SerializeField] string dodgeLayerName = "Dodge";

    int dodgeLayer;
    bool isDodging;
    float dodgeStartTime;
    public bool IsDodging => isDodging;
    public bool IsMovementLocked => isDodging || isRecovering;
    DodgeDirection currentDirection;

    Rigidbody rb;
    Vector3 dodgeVelocity;

    bool isRecovering;
    float recoveryStartTime;

    [Header("Perfect Dodge")]
    public bool hasPerfectDodgeBuff;

    void Awake()
    {
        if (!animator)
            animator = GetComponent<Animator>();

        dodgeLayer = animator.GetLayerIndex(dodgeLayerName);
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        //full velocity
        if (isDodging)
        {
            rb.linearVelocity = new Vector3(
                dodgeVelocity.x,
                rb.linearVelocity.y,
                dodgeVelocity.z
            );
            return;
        }

        //smoothly decay dodge velocity
        if (isRecovering)
        {
            float t = (Time.time - recoveryStartTime) / dodgeProfile.recoveryTime;

            if (t >= 1f)
            {
                isRecovering = false;
                dodgeVelocity = Vector3.zero;
                return;
            }

            Vector3 blended =
                Vector3.Lerp(dodgeVelocity, Vector3.zero, t);

            rb.linearVelocity = new Vector3(
                blended.x,
                rb.linearVelocity.y,
                blended.z
            );
        }
    }



    public void StartDodge(Vector2 inputDirection)
    {
        if (!canDodge || isDodging || dodgeProfile == null)
            return;

        currentDirection = ResolveDirection(inputDirection);
        isDodging = true;
        dodgeStartTime = Time.time;

        dodgeVelocity =
    DirectionToWorld(currentDirection) *
    dodgeProfile.dodgeSpeed;

        animator.SetLayerWeight(dodgeLayer, 1f);
        animator.Play(GetDodgeState(currentDirection), dodgeLayer, 0f);

        Invoke(nameof(EndDodge), dodgeProfile.dodgeDuration);
    }

    void EndDodge()
    {
        isDodging = false;
        isRecovering = true;
        recoveryStartTime = Time.time;

        animator.SetLayerWeight(dodgeLayer, 0f);
    }

    
    public DodgeResult EvaluateHit()
    {
        if (!isDodging)
            return DodgeResult.None;

        float elapsed = Time.time - dodgeStartTime;

        if (elapsed <= dodgeProfile.perfectWindow)
        {
            hasPerfectDodgeBuff = true;

            // gain combat resource on perfect dodge
            CombatResourceController resource =
                GetComponent<CombatResourceController>();

            if (resource)
                resource.Gain(20f);

            return DodgeResult.PerfectDodged;
        }

        if (elapsed <= dodgeProfile.iFrameTime)
            return DodgeResult.Dodged;

        return DodgeResult.None;
    }
    

    public bool ConsumePerfectDodge()
    {
        if (!hasPerfectDodgeBuff)
            return false;

        hasPerfectDodgeBuff = false;
        return true;
    }

    DodgeDirection ResolveDirection(Vector2 input)
    {
        if (input.magnitude < 0.1f)
            return DodgeDirection.Backward;

        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            return input.x > 0 ? DodgeDirection.Right : DodgeDirection.Left;

        return input.y > 0 ? DodgeDirection.Forward : DodgeDirection.Backward;
    }

    string GetDodgeState(DodgeDirection dir)
    {
        return dir switch
        {
            DodgeDirection.Forward => dodgeProfile.forwardDodgeState,
            DodgeDirection.Backward => dodgeProfile.backwardDodgeState,
            DodgeDirection.Left => dodgeProfile.leftDodgeState,
            DodgeDirection.Right => dodgeProfile.rightDodgeState,
            _ => dodgeProfile.backwardDodgeState
        };
    }

    Vector3 DirectionToWorld(DodgeDirection dir)
    {
        Transform refTransform = animator.transform;

        return dir switch
        {
            DodgeDirection.Forward => refTransform.forward,
            DodgeDirection.Backward => -refTransform.forward,
            DodgeDirection.Left => -refTransform.right,
            DodgeDirection.Right => refTransform.right,
            _ => -refTransform.forward
        };
    }

}
