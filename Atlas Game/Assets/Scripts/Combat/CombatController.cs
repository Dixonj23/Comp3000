using System.Collections;
using UnityEngine;


public class CombatController : MonoBehaviour
{
    public Animator animator;
    HitboxAnchorMap anchorMap;
    public bool IsAttacking { get; private set; }
    public bool IsMovementLocked { get; private set; }

    private int combatLayer;
    private int fullBodyAttackLayer;

    public Rigidbody rb;
    Coroutine lungeRoutine;


    [Header("Soft Targeting")]
    [SerializeField] float minLungeDistance = 0.2f;
    [SerializeField] float targetSearchRadius = 2.0f;
    [SerializeField] float targetMaxAngle = 45f;
    [SerializeField] LayerMask targetLayers;
    [SerializeField] Transform facingTransform;

    [Header("Attack Spacing")]
    [SerializeField] float baseCombatGap = 0.25f;



    public Transform CurrentTarget { get; set; }



    void Awake()
    {
        anchorMap = GetComponent<HitboxAnchorMap>();
        combatLayer = animator.GetLayerIndex("Combat");
        fullBodyAttackLayer = animator.GetLayerIndex("FullBodyAttack");
    }

    public void PerformAttack(AttackData attack)
    {
        //Debug.Log("Performing attack: " + attack.attackName);

        if (attack == null)
        {
           // Debug.LogError("PerformAttack called with NULL AttackData");
            return;
        }

        if (IsAttacking) return;
        StartCoroutine(AttackRoutine(attack));
    }
    IEnumerator AttackRoutine(AttackData attack)
    {
        IsAttacking = true;

        Transform lungeTarget = FindSoftTarget();

        int layer = attack.bodyType == AttackBodyType.FullBody
        ? fullBodyAttackLayer
        : combatLayer;

        if (attack.bodyType == AttackBodyType.FullBody)
        {
            animator.SetBool("moveLock", true);
        }

        animator.Play(attack.attackName, layer, 0f);

        if (lungeTarget)
        {
            Vector3 lookDir = lungeTarget.position - rb.position;
            lookDir.y = 0f;

            if (lookDir.sqrMagnitude > 0.01f)
            {
                Quaternion look = Quaternion.LookRotation(lookDir);
                rb.MoveRotation(
                    Quaternion.Slerp(
                        rb.rotation,
                        look,
                        0.25f
                    )
                );
            }
        }


        yield return new WaitForSeconds(attack.windupTime);

        GameObject hitbox = SpawnHitbox(attack);

        if (lungeTarget)
        {
            Vector3 toTarget = lungeTarget.position - rb.position;
            toTarget.y = 0f;

            float dist = toTarget.magnitude;

            if (attack.lungeDistance > 0f)
            {
                if (lungeRoutine != null)
                    StopCoroutine(lungeRoutine);

                lungeRoutine = StartCoroutine(
                    AttackLunge(attack, lungeTarget)
                );
            }
        }

        yield return new WaitForSeconds(attack.activeTime);
        Destroy(hitbox);

        yield return new WaitForSeconds(attack.recoveryTime);
        IsAttacking = false;
        animator.SetBool("moveLock", false);

        //Debug.Log("Attack ended, IsAttacking = " + IsAttacking);
        GetComponent<PlayerCombatController>()?.OnAttackFinished();
    }

    GameObject SpawnHitbox(AttackData attack)
    {
        Transform anchor = anchorMap.GetAnchor(attack.hitboxAnchor);
        if (!anchor) return null;

        Vector3 spawnPos =
            anchor.position +
            anchor.TransformDirection(attack.hitboxOffset);

        GameObject hb = Instantiate(
            attack.hitboxPrefab,
            spawnPos,
            anchor.rotation
        );

        AttackHitbox hitbox = hb.GetComponent<AttackHitbox>();
        hitbox.Init(this, attack);
        hitbox.followTarget = anchor;

        Physics.SyncTransforms();
        return hb;
    }

    public string GetSectionIdForAnchor(HitboxAnchor anchor)
    {
        return anchor switch
        {
            HitboxAnchor.LeftHand => "LeftArm",
            HitboxAnchor.RightHand => "RightArm",
            HitboxAnchor.LeftFoot => "LeftLeg",
            HitboxAnchor.RightFoot => "RightLeg",
            _ => "Torso"
        };
    }

    IEnumerator AttackLunge(AttackData attack, Transform target)
    {
        Vector3 startPos = rb.position;

        Vector3 toTarget = target.position - startPos;
        toTarget.y = 0f;

        float dist = toTarget.magnitude;
        if (dist <= minLungeDistance)
            yield break;



        float contactDist = GetContactDistance(target) + attack.extraCombatGap;

        float lungeDist = Mathf.Min(
            attack.lungeDistance,
            dist - contactDist
        );

        if (lungeDist <= 0f)
            yield break;

        Vector3 dir = toTarget.normalized;
        Vector3 targetPos = startPos + dir * lungeDist;

        float t = 0f;

        while (t < attack.lungeDuration)
        {
            t += Time.deltaTime;
            float alpha = t / attack.lungeDuration;

            rb.MovePosition(
                Vector3.Lerp(startPos, targetPos, alpha)
            );

            yield return null;
        }
    }




    Transform FindSoftTarget()
    {
        Vector3 origin = rb.position;
        Vector3 forward = facingTransform.forward;

        Debug.Log($"[LUNGE] Searching for targets from {transform.name}");


        Collider[] hits = Physics.OverlapSphere(
            origin,
            targetSearchRadius,
            targetLayers
        );

        //Debug.Log($"[LUNGE] Found {hits.Length} colliders in radius");


        Transform bestTarget = null;
        float bestScore = float.MaxValue;

        foreach (var hit in hits)
        {
            //Debug.Log($"[LUNGE] Hit collider: {hit.name} Layer: {LayerMask.LayerToName(hit.gameObject.layer)}");

            if (hit.transform == transform)
                continue;

            Vector3 to = hit.transform.position - origin;
            to.y = 0f;

            float dist = to.magnitude;
            if (dist < 0.01f)
                continue;

            float angle = Vector3.Angle(forward, to.normalized);
            if (angle > targetMaxAngle)
                continue;

            // Score: prefer closer + more centered targets
            float score = dist + angle * 0.02f;

            if (score < bestScore)
            {
                bestScore = score;
                bestTarget = hit.transform;
            }
        }

        return bestTarget;
    }

    float GetContactDistance(Transform target)
    {
        float attackerRadius = 0.5f;
        float targetRadius = 0.5f;

        Collider attackerCol = GetComponentInChildren<Collider>();
        Collider targetCol = target.GetComponentInChildren<Collider>();

        if (attackerCol is CapsuleCollider ac)
            attackerRadius = ac.radius;
        else if (attackerCol is SphereCollider asph)
            attackerRadius = asph.radius;

        if (targetCol is CapsuleCollider tc)
            targetRadius = tc.radius;
        else if (targetCol is SphereCollider tsph)
            targetRadius = tsph.radius;

        return attackerRadius + targetRadius + baseCombatGap;
    }


}

