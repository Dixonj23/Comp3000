using UnityEngine;

public enum HitDirection
{
    Front,
    Back,
    Left,
    Right
}

[CreateAssetMenu(menuName = "Combat/Hit Reaction Profile")]
public class HitReactionProfile : ScriptableObject
{
    public string frontHitState;
    public string backHitState;
    public string leftHitState;
    public string rightHitState;

    public float reactionDuration = 0.3f;
}
