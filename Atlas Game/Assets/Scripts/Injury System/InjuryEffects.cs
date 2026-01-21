using System.Collections;
using UnityEngine;
using static UnityEditorInternal.VersionControl.ListControl;
using static UnityEngine.Rendering.CoreUtils;

public class InjuryEffects : MonoBehaviour
{
    public bool IsDead { get; private set; }

    BodyHealth health;
    CombatController combat;
    EnemyAIController ai;
    PlayerMovement movement;
    Animator anim;
    public Rigidbody rb;

    private void Start()
    {
        health.OnSectionStageChanged += HandleStage;
    }

    private void Awake()
    {
        health = GetComponent<BodyHealth>();
        combat = GetComponent<CombatController>();
        ai = GetComponent<EnemyAIController>();
        movement = GetComponent<PlayerMovement>();
        anim = GetComponentInChildren<Animator>();
    }

    void HandleStage(string id, DamageStage stage)
    {
        //NEED TO LINK DAMAGE TYPES TO INJURY EFFECTS
        if (!health.sections.TryGetValue(id, out var sec)) return;

        if (sec.bludgeoningDamage > sec.def.bludgeoning)
        {
            //Fractured
        }
        if (sec.piercingDamage > sec.def.piercing)
        {
            //Pierced
        }
        if (sec.slashingDamage > sec.def.slashing)
        {
            //Bleeding
        }

        switch (id)
        {
            //example effects, currently dont do anything
            case "LeftArm":
                if (stage == DamageStage.Destroyed)
                {
                }
                break;
            case "Head":
                if (stage == DamageStage.Crippled)
                    anim.SetTrigger("Stunned");
                break;

            case "Torso":
                if (stage == DamageStage.Wounded)
                    anim.SetBool("BreathingHard", true);
                if (stage == DamageStage.Destroyed)
                {
                    if (!IsDead)
                    {
                        Die();
                    }
                }
                break;


        }
    }

    public void Die()
    {
        if (IsDead)
            return;

        IsDead = true;

        Debug.Log($"{gameObject.name} died");

        // Stop combat & movement
        if (combat) combat.enabled = false;
        if (movement) movement.enabled = false;
        if (ai) ai.enabled = false;

        // Disable animator control
        if (anim)
            anim.enabled = false;

        //Disable Input

        
    }
}


