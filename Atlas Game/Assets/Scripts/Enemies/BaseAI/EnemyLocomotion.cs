using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyLocomotion : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float turnSpeed = 12f;
    public float stopDistance = 1.6f;
    public float strafeRadius = 2.2f;

    int verticalHash;
    int horizontalHash;

    Rigidbody rb;
    Animator animator;
    DodgeController dodge;
    CombatController combat;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        dodge = GetComponent<DodgeController>();
        combat = GetComponent<CombatController>();

        verticalHash = Animator.StringToHash("Vertical");
        horizontalHash = Animator.StringToHash("Horizontal");
    }


    private void Update()
    {
        Debug.DrawRay(transform.position, transform.forward * 2f, Color.green);
        Debug.DrawRay(animator.transform.position, animator.transform.forward * 2f, Color.red);
    }

    public void MoveToTarget(Transform target)
    {
        if (!target) return;

        // Respect movement locks (full body attacks set moveLock bool; dodges lock via controller)
        if ((dodge != null && dodge.IsMovementLocked) || (animator != null && animator.GetBool("moveLock")))
            return;

        Vector3 to = target.position - transform.position;
        to.y = 0f;

        if (to.sqrMagnitude > 0.001f)
        {
            Quaternion look = Quaternion.LookRotation(to.normalized);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                look,
                Time.deltaTime * turnSpeed
            );
        }

        float dist = to.magnitude;
        if (dist <= stopDistance)
        {
            // Slow/stop
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            return;
        }

        Vector3 dir = to.normalized;

        // Face target smoothly
        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion look = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * turnSpeed);
        }

        // Move forward
        Vector3 vel = dir * moveSpeed;
        rb.linearVelocity = new Vector3(vel.x, rb.linearVelocity.y, vel.z);

        // Animation
        UpdateLocomotionAnim(dir);
    }

    public void StrafeAroundTarget(Transform target, float directionSign)
    {
        if (!target) return;

        if ((dodge != null && dodge.IsMovementLocked) || (animator != null && animator.GetBool("moveLock")))
            return;

        Vector3 to = target.position - transform.position;
        to.y = 0f;

        if (to.sqrMagnitude < 0.001f) return;

        Vector3 forward = to.normalized;
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

        // directionSign: -1 left, +1 right
        Vector3 desired = (forward * 0.2f + right * directionSign).normalized;


        if (to.sqrMagnitude > 0.001f)
        {
            Quaternion look = Quaternion.LookRotation(to.normalized);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                look,
                Time.deltaTime * turnSpeed
            );
        }

        Vector3 vel = desired * moveSpeed;
        rb.linearVelocity = new Vector3(vel.x, rb.linearVelocity.y, vel.z);

        UpdateLocomotionAnim(desired);
    }

    void UpdateLocomotionAnim(Vector3 worldMoveDir)
    {
        if (!animator) return;

        // Lock locomotion during attacks, kicks, dodges
        if (animator.GetBool("moveLock"))
        {
            animator.SetFloat(verticalHash, 0f);
            animator.SetFloat(horizontalHash, 0f);
            return;
        }

        // Convert world direction ? local input (same as player)
        Vector3 local = transform.InverseTransformDirection(worldMoveDir);

        float vertical = Mathf.Clamp(local.z, -1f, 1f);
        float horizontal = Mathf.Clamp(local.x, -1f, 1f);

        animator.SetFloat(verticalHash, vertical, 0.1f, Time.deltaTime);
        animator.SetFloat(horizontalHash, horizontal, 0.1f, Time.deltaTime);
    }

}

