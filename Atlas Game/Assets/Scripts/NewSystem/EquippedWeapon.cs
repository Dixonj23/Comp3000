using UnityEngine;
using System;

public class EquippedWeapon : MonoBehaviour
{
    public WeaponData data;
    public int durability;

    public event Action OnBroken;

    public void Equip(WeaponData newData)
    {
        data = newData;
        durability = data != null ? data.durabilityMax : 0;
    }

    public bool HasWeapon => data != null;

    public void Consume(int amount)
    {
        if (!HasWeapon) return;
        durability -= amount;
        if (durability <= 0)
        {
            data = null;
            durability = 0;
            OnBroken?.Invoke();
        }
    }
}
