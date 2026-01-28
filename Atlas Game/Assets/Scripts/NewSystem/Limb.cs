public enum LimbState { Healthy, Injured, Disabled }

[System.Serializable]
public class Limb
{
    public LimbType type;
    public int maxHP = 100;
    public int hp = 100;
    public LimbState state = LimbState.Healthy;

    public void ApplyLimbDamage(int amount)
    {
        hp = System.Math.Max(0, hp - amount);

        // Example thresholds (tune later)
        if (hp <= 0) state = LimbState.Disabled;
        else if (hp <= maxHP * 0.5f) state = LimbState.Injured;
        else state = LimbState.Healthy;
    }
}
