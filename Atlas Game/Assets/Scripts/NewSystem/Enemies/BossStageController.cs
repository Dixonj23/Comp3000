using UnityEngine;

public class BossStageController : MonoBehaviour
{
    public enum BossStage
    {
        Stage1_Armoured,
        Stage2_Frenzy,
        Stage3_LastStand
    }

    [Header("Current Stage")]
    public BossStage currentStage = BossStage.Stage1_Armoured;

    [Header("References")]
    [SerializeField] InjuryEffects injuryEffects;
    [SerializeField] AttackDatabase attackDatabase;
    [SerializeField] EnemyCombatController combatController;
    [SerializeField] LimbDropSystem limbDropSystem;
    [SerializeField] Animator animator;

    [Header("Stage 2 Trigger")]
    [SerializeField] bool stage2RequiresBothLegsDestroyed = true;

    [Header("Stage 3 Trigger")]
    [SerializeField] bool stage3RequiresBothArmsDestroyed = true;

    [Header("Stage 2 Drops")]
    [SerializeField]
    string[] stage2SectionsToRemove =
    {
        "Helmet",
        "ChestArmour",
        "LeftShoulderArmour",
        "RightShoulderArmour",
        "LeftGauntlet",
        "RightGauntlet",
        "Weapon"
    };

    bool stage2Triggered;
    bool stage3Triggered;

    void Awake()
    {
        if (injuryEffects == null)
            injuryEffects = GetComponent<InjuryEffects>();

        if (attackDatabase == null)
            attackDatabase = GetComponent<AttackDatabase>();

        if (combatController == null)
            combatController = GetComponent<EnemyCombatController>();

        if (limbDropSystem == null)
            limbDropSystem = GetComponent<LimbDropSystem>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        EnterStage1();
    }

    void Update()
    {
        CheckStageTransitions();
    }

    void CheckStageTransitions()
    {
        if (!stage2Triggered && ShouldEnterStage2())
        {
            EnterStage2();
        }

        if (stage2Triggered && !stage3Triggered && ShouldEnterStage3())
        {
            EnterStage3();
        }
    }

    bool ShouldEnterStage2()
    {
        if (injuryEffects == null)
            return false;

        if (stage2RequiresBothLegsDestroyed)
            return injuryEffects.legsDestroyed;

        return false;
    }

    bool ShouldEnterStage3()
    {
        if (injuryEffects == null)
            return false;

        if (stage3RequiresBothArmsDestroyed)
            return injuryEffects.leftArmDestroyed && injuryEffects.rightArmDestroyed;

        return false;
    }

    void EnterStage1()
    {
        currentStage = BossStage.Stage1_Armoured;

        if (attackDatabase != null)
            attackDatabase.SetBossStage(1);

        if (combatController != null)
        {
            combatController.SetAggressionMultiplier(1f);
            combatController.SetReactionSpeedMultiplier(1f);
        }
    }

    void EnterStage2()
    {
        stage2Triggered = true;
        currentStage = BossStage.Stage2_Frenzy;

        if (attackDatabase != null)
            attackDatabase.SetBossStage(2);

        if (limbDropSystem != null)
            limbDropSystem.RemoveSections(stage2SectionsToRemove);

        if (combatController != null)
        {
            combatController.SetAggressionMultiplier(1.6f);
            combatController.SetReactionSpeedMultiplier(1.35f);
            combatController.SetActionCooldownRange(new Vector2(0.35f, 0.65f));
        }

        if (animator != null)
            animator.SetTrigger("EnterFrenzy");

        Debug.Log($"{name} entered Stage 2: Frenzy");
    }

    void EnterStage3()
    {
        stage3Triggered = true;
        currentStage = BossStage.Stage3_LastStand;

        if (attackDatabase != null)
            attackDatabase.SetBossStage(3);

        if (combatController != null)
        {
            combatController.SetAggressionMultiplier(2f);
            combatController.SetReactionSpeedMultiplier(1.6f);
            combatController.SetActionCooldownRange(new Vector2(0.2f, 0.45f));
        }

        if (animator != null)
            animator.SetTrigger("EnterLastStand");

        Debug.Log($"{name} entered Stage 3: Last Stand");
    }
}