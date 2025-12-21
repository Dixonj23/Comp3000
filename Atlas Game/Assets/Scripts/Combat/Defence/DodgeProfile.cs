using UnityEngine;

public enum DodgeDirection
{
    Forward,
    Backward,
    Left,
    Right
}

[CreateAssetMenu(menuName = "Combat/Dodge Profile")]
public class DodgeProfile : ScriptableObject
{
    public string forwardDodgeState;
    public string backwardDodgeState;
    public string leftDodgeState;
    public string rightDodgeState;

    [Header("Movement")]
    public float dodgeSpeed = 6f;

    [Header("Recovery")]
    public float recoveryTime = 0.12f;

    public float dodgeDuration = 0.35f;
    public float iFrameTime = 0.25f;
    public float perfectWindow = 0.12f;
}
