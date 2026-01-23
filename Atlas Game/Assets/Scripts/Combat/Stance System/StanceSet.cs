using UnityEngine;

public enum CombatStance
{
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight
}


[CreateAssetMenu(menuName = "Combat/Stance Set")]
public class StanceSet : ScriptableObject
{
    public StanceData topLeft;
    public StanceData topRight;
    public StanceData bottomLeft;
    public StanceData bottomRight;

    public StanceData Get(CombatStance stance)
    {
        return stance switch
        {
            CombatStance.TopLeft => topLeft,
            CombatStance.TopRight => topRight,
            CombatStance.BottomLeft => bottomLeft,
            CombatStance.BottomRight => bottomRight,
            _ => topLeft
        };
    }
}

