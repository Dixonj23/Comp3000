using System.Collections;
using UnityEngine;
using static UnityEditorInternal.VersionControl.ListControl;
using static UnityEngine.Rendering.CoreUtils;

public class InjuryEffects : MonoBehaviour
{
    public BodyHealth health;
    public Animator anim;
    public Rigidbody rb;

    private void Start()
    {
        health.OnSectionStageChanged += HandleStage;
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
                    print("broken left arm");
                }
                break;
            case "Head":
                if (stage == DamageStage.Crippled)
                    anim.SetTrigger("Stunned");
                break;

            case "Torso":
                if (stage == DamageStage.Wounded)
                    anim.SetBool("BreathingHard", true);
                break;

        }
    }

}
