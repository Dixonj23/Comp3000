using UnityEngine;

[CreateAssetMenu(menuName = "Spells/Spell")]
public class SpellData : ScriptableObject
{
    public string spellName;

    [Header("Stats")]
    public float damage = 1f;
    public float speed = 10f;
    public float cooldown = 0.2f;

    [Header("Prefab")]
    public GameObject projectilePrefab;
}