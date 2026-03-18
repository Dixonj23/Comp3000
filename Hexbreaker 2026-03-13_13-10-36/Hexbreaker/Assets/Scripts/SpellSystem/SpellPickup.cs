using UnityEngine;

public class SpellPickup : MonoBehaviour
{
    public SpellData spell;

    public void Pickup(SpellCaster caster)
    {
        caster.SwapSpell(spell);
        Destroy(gameObject);
    }
}