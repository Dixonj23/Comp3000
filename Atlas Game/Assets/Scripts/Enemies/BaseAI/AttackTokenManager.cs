using UnityEngine;
using System.Collections.Generic;

public class AttackTokenManager : MonoBehaviour
{
    [SerializeField] int maxTokens = 2;

    HashSet<EnemyAIController> holders = new HashSet<EnemyAIController>();

    public bool TryAcquire(EnemyAIController ai)
    {
        if (holders.Contains(ai))
            return true;

        if (holders.Count >= maxTokens)
            return false;

        holders.Add(ai);
        return true;
    }

    public void Release(EnemyAIController ai)
    {
        holders.Remove(ai);
    }
}
