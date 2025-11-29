using UnityEngine;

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




        switch (id)
        {
            //example effects, currently dont do anything
            case "LeftLeg":
                if (stage == DamageStage.Crippled)
                    anim.SetFloat("LimpAmount", 1f);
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
