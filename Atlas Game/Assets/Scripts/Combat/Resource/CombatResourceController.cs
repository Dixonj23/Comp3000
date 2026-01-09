using UnityEngine;

public class CombatResourceController : MonoBehaviour
{
    [Header("Resource Settings")]
    [SerializeField] int maxCrystals = 3;
    [SerializeField] float fillPerCrystal = 100f;

    float currentFill;
    int currentCrystals;

    public int CurrentCrystals => currentCrystals;
    public float CurrentFill01 => currentFill / fillPerCrystal;

    //Gain resource
    public void Gain(float amount)
    {
        Debug.Log($"Resource: {currentCrystals}/{maxCrystals} ({CurrentFill01:P0})");
        if (currentCrystals >= maxCrystals)
            return;

        currentFill += amount;

        while (currentFill >= fillPerCrystal && currentCrystals < maxCrystals)
        {
            currentFill -= fillPerCrystal;
            currentCrystals++;
        }
    }

    //Spend resource
    public bool Spend(int crystals)
    {
        if (currentCrystals < crystals)
            return false;

        currentCrystals -= crystals;
        return true;
    }

    // === DEBUG / RESET ===
    public void ResetResource()
    {
        currentFill = 0f;
        currentCrystals = 0;
    }
}
