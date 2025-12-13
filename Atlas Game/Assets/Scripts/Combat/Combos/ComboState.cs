using UnityEngine;

public class ComboState
{
    public ComboChain activeChain;
    public int stepIndex;
    public float lastInputTime;

    public void Reset()
    {
        activeChain = null;
        stepIndex = 0;
    }
}
