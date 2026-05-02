using UnityEngine;

public class InjuryEffects : MonoBehaviour
{
    public bool IsDead { get; private set; }

    BodyHealth health;
    PlayerMovement movement;
    Animator anim;
    EnemyBrain ai;
    EnemyLocomotion aiMove;
    InputManager input;
    public Rigidbody rb;

    public bool leftLegDestroyed;
    public bool rightLegDestroyed;

    public bool legsDestroyed => leftLegDestroyed && rightLegDestroyed;

    public bool leftArmDestroyed;
    public bool rightArmDestroyed;

    public bool armsDestroyed => leftArmDestroyed && rightArmDestroyed;

    public bool hipsDestroyed;

    private void Start()
    {
        health.OnSectionStageChanged += HandleStage;
    }

    private void Awake()
    {
        health = GetComponent<BodyHealth>();
        movement = GetComponent<PlayerMovement>();
        anim = GetComponentInChildren<Animator>();
        ai = GetComponent<EnemyBrain>();
        aiMove = GetComponent<EnemyLocomotion>();
        input = GetComponentInChildren<InputManager>();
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
            case "LeftLegUpper":
            case "LeftLegLower":
            case "LeftFoot":
                if (stage == DamageStage.Destroyed)
                {
                    leftLegDestroyed = true;
                }
                break;

            case "RightLegUpper":
            case "RightLegLower":
            case "RightFoot":
                if (stage == DamageStage.Destroyed)
                {
                    rightLegDestroyed = true;
                }
                break;


            case "LeftArm":
                if (stage == DamageStage.Destroyed)
                {
                    leftArmDestroyed = true;
                }
                break;
            case "LeftForeArm":
                if (stage == DamageStage.Destroyed)
                {
                    leftArmDestroyed = true;
                }
                break;
            case "LeftHand":
                if (stage == DamageStage.Destroyed)
                {
                    leftArmDestroyed = true;
                }
                break;


            case "RightArm":
                if (stage == DamageStage.Destroyed)
                {
                    rightArmDestroyed = true;
                }
                break;
            case "RightForeArm":
                if (stage == DamageStage.Destroyed)
                {
                    rightArmDestroyed = true;
                }
                break;
            case "RightHand":
                if (stage == DamageStage.Destroyed)
                {
                    rightArmDestroyed = true;
                }
                break;


            case "Head":

            case "Torso":
                if (stage == DamageStage.Destroyed)
                {
                    if (!IsDead)
                    {
                        Die();
                    }
                }
                break;

            case "Hips":
                if (stage == DamageStage.Destroyed)
                    hipsDestroyed = true;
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
        if (movement) movement.enabled = false;


        // Disable animator control
        if (anim)
            anim.enabled = false;

        if (rb)
            rb.AddForce( new Vector3(0,5,0), ForceMode.Impulse);

        //Disable ai
        if (ai)
        {
            ai.CurrentState = EnemyState.Idle;
            ai.enabled = false;
        }
            

        if (aiMove)
            aiMove.enabled = false;


        //Disable Input
        if (input)
            input.enabled = false;

    }
}


