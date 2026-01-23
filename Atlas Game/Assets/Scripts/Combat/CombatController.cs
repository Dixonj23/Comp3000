using Mono.Cecil;
using System.Collections;
using UnityEngine;

public enum CombatInput
{
    Light,
    Heavy,
    Enhance,
    Forward,
    Back
}

public class CombatController : MonoBehaviour
{
    [Header("Core")]
    public bool IsAttacking { get; private set; }

    [SerializeField] Animator animator;
    [SerializeField] Transform facingTransform; // orientation
    [SerializeField] Transform hitboxRoot;

    [Header("Movement Lock")]
    public bool moveLock;

    [Header("Attack Magnetism")]
    [SerializeField] float baseCombatGap = 0.25f;
    [SerializeField] float minLungeDistance = 0.2f;
    [SerializeField] float targetSearchRadius = 2f;
    [SerializeField] float targetMaxAngle = 75f;
    [SerializeField] LayerMask targetLayers;

    Rigidbody rb;
    StanceController stance;
    DodgeController dodge;
    CombatResourceController resource;
    HitboxAnchorMap hitboxAnchorMap;

    Coroutine attackRoutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        stance = GetComponent<StanceController>();
        dodge = GetComponent<DodgeController>();
        resource = GetComponent<CombatResourceController>();
        hitboxAnchorMap = GetComponent<HitboxAnchorMap>();

        if (!animator)
            animator = GetComponentInChildren<Animator>();

        if (!facingTransform)
            facingTransform = transform;
    }

    //combat entry point
    public void ReceiveCombatIntent(CombatInput input)
    {
        if (IsAttacking)
            return;

        if (input == CombatInput.Enhance)
        {
            TryEmpower();
            return;
        }

        bool enhanced =
            stance.IsEnhanced ||
            (dodge != null && dodge.ConsumePerfectDodge());

        AttackData attack = stance.ResolveAttack(input, enhanced);
        if (!attack)
            return;

        if (enhanced)
            stance.ConsumeEnhance();

        attackRoutine = StartCoroutine(AttackRoutine(attack));
    }

    //attack execution
    IEnumerator AttackRoutine(AttackData attack)
    {
        IsAttacking = true;
        moveLock = true;

        animator.Play(attack.attackName);

        TryAttackLunge(attack);

        yield return new WaitForSeconds(attack.windupTime);

        Transform anchor = ResolveHitboxAnchor(attack);

        GameObject hitbox = Instantiate(
            attack.hitboxPrefab,
            anchor.position + anchor.TransformDirection(attack.hitboxOffset),
            anchor.rotation
        );

        AttackHitbox hb = hitbox.GetComponent<AttackHitbox>();
        if (hb != null)
        {
            hb.Init(this, attack);
            hb.followTarget = anchor; //follow limb
        }

        yield return new WaitForSeconds(attack.activeTime);
        Destroy(hitbox);

        yield return new WaitForSeconds(attack.recoveryTime);

        moveLock = false;
        IsAttacking = false;
    }

    //hitbox positioning
    Transform ResolveHitboxAnchor(AttackData attack)
    {
        if (hitboxAnchorMap != null)
        {
            Transform anchor = hitboxAnchorMap.GetAnchor(attack.hitboxAnchor);
            if (anchor != null)
                return anchor;
        }

        // Fallback (root / chest)
        return hitboxRoot;
    }

    //empower
    void TryEmpower()
    {
        if (stance.IsEnhanced)
            return;

        if (resource != null && resource.Spend(1))
        {
            stance.ActivateEnhance();
        }
    }

    //soft lunge
    void TryAttackLunge(AttackData attack)
    {
        Transform target = FindSoftTarget();
        if (!target)
            return;

        Vector3 toTarget = target.position - rb.position;
        toTarget.y = 0f;

        float dist = toTarget.magnitude;
        if (dist <= minLungeDistance)
            return;

        float contactDist = GetContactDistance(target);
        float lungeDist = Mathf.Min(
            attack.lungeDistance,
            dist - contactDist
        );

        if (lungeDist <= 0f)
            return;

        StartCoroutine(LungeRoutine(toTarget.normalized, lungeDist, attack.lungeDuration));
    }

    IEnumerator LungeRoutine(Vector3 dir, float dist, float duration)
    {
        Vector3 start = rb.position;
        Vector3 end = start + dir * dist;

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            rb.MovePosition(Vector3.Lerp(start, end, t / duration));
            yield return null;
        }
    }

    Transform FindSoftTarget()
    {
        Collider[] hits = Physics.OverlapSphere(
            rb.position,
            targetSearchRadius,
            targetLayers,
            QueryTriggerInteraction.Ignore
        );

        Transform best = null;
        float bestScore = float.MaxValue;

        foreach (var hit in hits)
        {
            if (hit.attachedRigidbody == rb)
                continue;

            Transform root = hit.transform.root;
            Vector3 to = root.position - rb.position;
            to.y = 0f;

            float dist = to.magnitude;
            if (dist < 0.1f)
                continue;

            float angle = Vector3.Angle(facingTransform.forward, to.normalized);
            if (angle > targetMaxAngle)
                continue;

            float score = dist + angle * 0.02f;
            if (score < bestScore)
            {
                bestScore = score;
                best = root;
            }
        }

        return best;
    }

    float GetContactDistance(Transform target)
    {
        float selfRadius = 0.5f;
        float targetRadius = 0.5f;

        if (TryGetComponent(out CapsuleCollider selfCol))
            selfRadius = selfCol.radius;

        if (target.TryGetComponent(out CapsuleCollider targetCol))
            targetRadius = targetCol.radius;

        return selfRadius + targetRadius + baseCombatGap;
    }
}


