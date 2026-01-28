using UnityEngine;

public class Combatant : MonoBehaviour
{
    public int maxHP = 100;
    public int hp = 100;

    public int maxPoise = 100;
    public int poise = 100;

    public LimbManager limbManager;
    public EquippedWeapon equippedWeapon;

    private void Reset()
    {
        limbManager = GetComponentInChildren<LimbManager>();
        equippedWeapon = GetComponentInChildren<EquippedWeapon>();
    }

    public void ApplyHealth(int dmg) => hp = Mathf.Max(0, hp - dmg);

    public void ApplyPoise(int dmg)
    {
        poise = Mathf.Max(0, poise - dmg);
        // later: if poise==0 -> stagger state
    }
}

