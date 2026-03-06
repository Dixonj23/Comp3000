using UnityEngine;

public enum AttackType { Light, Heavy }
public enum AttackContext { Idle, Moving, Sprint, Dodge }
public enum AttackDirection { Neutral, Forward, Back, Left, Right }
public enum LimbBias { Any, Head, Upper, Arms, Legs }

public struct CombatIntent
{
    public AttackType attackType;
    public AttackContext context;
    public AttackDirection direction;
    public LimbBias limbBias;
}


public class CombatIntentResolver : MonoBehaviour
{
    [SerializeField] bool usePlayerInput = true;


    InputManager input;
    PlayerMovement playerMovement;

    CombatIntent? bufferedIntent;
    float bufferTime;
    const float inputBufferDuration = 0.5f;


    // timing for dodge/sprint followups
    float lastDodgeTime;
    const float dodgeFollowupWindow = 0.4f;

    void Awake()
    {
        input = GetComponent<InputManager>();
        playerMovement = GetComponent<PlayerMovement>();
    }


    public void Update()
    {
        if (!usePlayerInput)
            return;

        if (input == null)
            return;

        // Capture intent the moment the button is pressed
        if (bufferedIntent == null)
        {
            if (input.lightAttack_Input)
            {
                bufferedIntent = BuildIntent(AttackType.Light);
                bufferTime = Time.time;
                input.lightAttack_Input = false;
            }
            else if (input.heavyAttack_Input)
            {
                bufferedIntent = BuildIntent(AttackType.Heavy);
                bufferTime = Time.time;
                input.heavyAttack_Input = false;
            }
        }
    }

    CombatIntent BuildIntent(AttackType type)
    {
        CombatIntent intent = new CombatIntent();
        intent.attackType = type;

        if (Time.time - lastDodgeTime <= dodgeFollowupWindow)
        {
            intent.context = AttackContext.Dodge;
        }
        else if (playerMovement != null && playerMovement.isSprinting)
        {
            intent.context = AttackContext.Sprint;
        }
        else if (input != null && input.moveAmount > 0.1f)
        {
            intent.context = AttackContext.Moving;
        }
        else
        {
            intent.context = AttackContext.Idle;
        }

        intent.direction = input != null
            ? ResolveDirection(input.movementInput)
            : AttackDirection.Forward;

        intent.limbBias = input != null
            ? ResolveLimbBias()
            : LimbBias.Any;

        return intent;
    }

    public bool HasBufferedIntent(out CombatIntent intent)
    {
        intent = default;

        if (bufferedIntent == null)
            return false;

        if (Time.time - bufferTime > inputBufferDuration)
        {
            bufferedIntent = null;
            return false;
        }

        intent = bufferedIntent.Value;
        return true;
    }

    public void ConsumeIntent()
    {
        bufferedIntent = null;
    }

    public void RegisterDodge()
    {
        lastDodgeTime = Time.time;
    }

    AttackDirection ResolveDirection(Vector2 move)
    {
        if (move.magnitude < 0.1f)
            return AttackDirection.Neutral;

        if (Mathf.Abs(move.y) > Mathf.Abs(move.x))      
            return move.y > 0 ? AttackDirection.Forward : AttackDirection.Back;
        else
            return move.x > 0 ? AttackDirection.Right : AttackDirection.Left;
    }

    LimbBias ResolveLimbBias()
    {
        //Basic for now, link to specific attacks later

        Vector2 mouse = input.mouseDelta;

        if (mouse.y > 0.3f)
            return LimbBias.Head;
        if (mouse.y < -0.3f)
            return LimbBias.Legs;
        if (Mathf.Abs(mouse.x) > 0.3f)
            return LimbBias.Arms;

        return LimbBias.Upper;
    }

    public void InjectIntent(CombatIntent intent)
    {
        bufferedIntent = intent;
        bufferTime = Time.time;

        //Debug.Log($"{name} injected intent");
    }
}

