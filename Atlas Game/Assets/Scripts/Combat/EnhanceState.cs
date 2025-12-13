using UnityEngine;

public class EnhanceState : MonoBehaviour
{
    public bool isEnhanced;

    public void Activate()
    {
        isEnhanced = true;
    }

    public void Consume()
    {
        isEnhanced = false;
    }
}

