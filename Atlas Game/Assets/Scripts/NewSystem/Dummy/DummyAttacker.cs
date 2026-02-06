using UnityEngine;
using System.Collections;

public class DummyAttacker : MonoBehaviour
{
    public AttackData attack;
    public float attackInterval = 1.5f;

    CombatBrain combatBrain;

    void Awake()
    {
        combatBrain = GetComponent<CombatBrain>();
    }

    void Start()
    {
        StartCoroutine(AttackLoop());
    }

    IEnumerator AttackLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(attackInterval);

            combatBrain.TryForceAttack(attack);
        }
    }
}
