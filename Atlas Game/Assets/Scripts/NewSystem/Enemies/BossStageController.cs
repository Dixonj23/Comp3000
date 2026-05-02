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
        "Head",
        "Torso",
        "LeftArm",
        "RightArm"
    };

    bool stage2Triggered;
    bool stage3Triggered;
    bool defeated = false;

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

        if (currentStage == BossStage.Stage3_LastStand && ShouldDieFromHipBreak() && defeated != true)
        {
            DieFromHipBreak();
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

    bool ShouldDieFromHipBreak()
    {
        return injuryEffects != null && injuryEffects.hipsDestroyed;
    }

    void DieFromHipBreak()
    {
        Debug.Log($"{name} died because hips were destroyed in Stage 3.");

        defeated = true;

        if (limbDropSystem != null)
            limbDropSystem.RemoveSections("Hammer");

        injuryEffects.Die();
    }

    void EnterStage1()
    {
        currentStage = BossStage.Stage1_Armoured;

        if (attackDatabase != null)
            attackDatabase.SetBossStage(1);

        combatController.SetDodgingAllowed(false);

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

        combatController.SetDodgingAllowed(true);

        if (combatController != null)
        {
            combatController.SetAggressionMultiplier(2.0f);
            combatController.SetReactionSpeedMultiplier(2.0f);
            combatController.SetActionCooldownRange(new Vector2(0.35f, 0.65f));
        }

        if (animator != null)
            animator.SetTrigger("EnterFrenzy");

        Debug.Log($"{name} entered Stage 2: Frenzy");

        //skip to stage 3 (due to lack of animations in prototype)
        EnterStage3();
    }

    void EnterStage3()
    {
        stage3Triggered = true;
        currentStage = BossStage.Stage3_LastStand;

        if (attackDatabase != null)
            attackDatabase.SetBossStage(3);

        combatController.SetDodgingAllowed(true);

        if (combatController != null)
        {
            combatController.SetAggressionMultiplier(5.0f);
            combatController.SetReactionSpeedMultiplier(4.0f);
            combatController.SetActionCooldownRange(new Vector2(0.2f, 0.45f));
        }

        if (animator != null)
            animator.SetTrigger("EnterLastStand");

        Debug.Log($"{name} entered Stage 3: Last Stand");
    }
}