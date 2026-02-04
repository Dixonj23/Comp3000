using UnityEngine;

public class Testing : MonoBehaviour
{
    CombatIntentResolver intentResolver;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        intentResolver = GetComponent<CombatIntentResolver>();
    }

    void Update()
    {
        if (intentResolver.HasBufferedIntent(out CombatIntent intent))
        {
            Debug.Log(
                $"ATTACK: {intent.attackType} | {intent.context} | {intent.direction} | {intent.limbBias}"
            );
        }
    }

}
