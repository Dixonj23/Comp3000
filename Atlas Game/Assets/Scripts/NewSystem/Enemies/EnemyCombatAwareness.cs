using UnityEngine;

public class EnemyCombatAwareness : MonoBehaviour
{
    EnemyPerception perception;

    CombatBrain playerBrain;
    DefensiveController playerDefense;

    public bool PlayerAttacking { get; private set; }
    public bool PlayerBlocking { get; private set; }
    public bool PlayerVulnerable { get; private set; }

    float lastPlayerAttackEndTime;
    public float punishWindow = 0.6f;

    void Awake()
    {
        perception = GetComponent<EnemyPerception>();
    }

    void Update()
    {
        if (perception == null || perception.player == null)
            return;

        if (playerBrain == null)
            playerBrain = perception.player.GetComponent<CombatBrain>();

        if (playerDefense == null)
            playerDefense = perception.player.GetComponent<DefensiveController>();

        UpdateAwareness();
    }

    void UpdateAwareness()
    {
        if (playerBrain != null)
        {
            PlayerAttacking = playerBrain.isAttacking;

            if (!playerBrain.isAttacking)
                lastPlayerAttackEndTime = Time.time;
        }

        if (playerDefense != null)
        {
            PlayerBlocking =
                playerDefense.CurrentState == DefenseState.Blocking;
        }

        PlayerVulnerable =
            Time.time - lastPlayerAttackEndTime <= punishWindow;
    }
}