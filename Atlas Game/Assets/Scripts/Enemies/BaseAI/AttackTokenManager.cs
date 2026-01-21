using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class AttackTokenManager : MonoBehaviour
{
    [SerializeField] int maxTokens = 2;

    class TokenEntry
    {
        public EnemyAIController ai;
        public float lastAttackTime;
    }

    List<TokenEntry> active = new List<TokenEntry>();

    public bool TryAcquire(EnemyAIController requester)
    {
        // Already has a token
        if (active.Any(e => e.ai == requester))
            return true;

        // Free slot
        if (active.Count < maxTokens)
        {
            GrantToken(requester);
            return true;
        }

        // Check if requester should replace someone
        TokenEntry lowest = active
            .OrderBy(e => ComputePriority(e.ai))
            .First();

        if (ComputePriority(requester) > ComputePriority(lowest.ai))
        {
            RevokeToken(lowest.ai);
            GrantToken(requester);
            return true;
        }

        return false;
    }

    void GrantToken(EnemyAIController ai)
    {
        active.Add(new TokenEntry
        {
            ai = ai,
            lastAttackTime = Time.time
        });
    }

    void RevokeToken(EnemyAIController ai)
    {
        active.RemoveAll(e => e.ai == ai);
        ai.OnAttackTokenRevoked();
    }

    public void Release(EnemyAIController ai)
    {
        active.RemoveAll(e => e.ai == ai);
    }

    float ComputePriority(EnemyAIController ai)
    {
        Transform player = ai.target;
        if (!player)
            return 0f;

        Vector3 toPlayer = player.position - ai.transform.position;
        float dist = toPlayer.magnitude;

        // 1?? Distance (closer = higher)
        float distanceScore = Mathf.Clamp01(1f - dist / ai.attackDistance);

        // 2?? Facing (already aligned = higher)
        float facingScore = Vector3.Dot(
            ai.transform.forward,
            toPlayer.normalized
        );
        facingScore = Mathf.Clamp01((facingScore + 1f) * 0.5f);

        // 3?? Anti-spam (recent attackers get penalized)
        float recencyPenalty = active
            .FirstOrDefault(e => e.ai == ai)?
            .lastAttackTime ?? 0f;

        float timeSince = Time.time - recencyPenalty;
        float recencyScore = Mathf.Clamp01(timeSince / 3f);

        // Weighted sum
        return
            distanceScore * 0.5f +
            facingScore * 0.35f +
            recencyScore * 0.15f;
    }
}
