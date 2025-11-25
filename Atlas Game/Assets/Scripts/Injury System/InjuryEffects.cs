using UnityEngine;

public class InjuryEffects : MonoBehaviour
{
    public BodyHealth health;
    public AnimatorManager anim;
    public PlayerMovement playerMovement;

    private void Start()
    {
        health.OnSectionStageChanged += HandleStage;
    }

    void HandleStage(string id, DamageStage stage)
    {
        switch (id)
        {
            case "LeftLeg":
                if (stage == DamageStage.Crippled)
                    anim.animator.SetFloat("LimpAmount", 1f);
                break;
            case "Head":
                if (stage == DamageStage.Crippled)
                    anim.animator.SetTrigger("Stunned");
                break;

            case "Torso":
                if (stage == DamageStage.Wounded)
                    anim.animator.SetBool("BreathingHard", true);
                break;

        }
    }
}
