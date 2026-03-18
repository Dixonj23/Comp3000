using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpellCaster : MonoBehaviour
{
    [Header("Spell Slots")]
    public SpellData spellSlot1;
    public SpellData spellSlot2;

    [Header("Casting")]
    public Transform castPoint;

    [Header("Pickups")]
    private SpellPickup nearbyPickup;

    private PlayerInputActions inputActions;

    private float lastCastTime1;
    private float lastCastTime2;

    void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    void OnEnable()
    {
        inputActions.Enable();

        inputActions.Player.FireLeft.performed += ctx => TryCast(1);
        inputActions.Player.FireRight.performed += ctx => TryCast(2);

        inputActions.Player.Interact.performed += ctx =>
        {
            if (nearbyPickup != null)
                nearbyPickup.Pickup(this);
        };
    }

    void OnDisable()
    {
        inputActions.Player.FireLeft.performed -= ctx => TryCast(1);
        inputActions.Player.FireRight.performed -= ctx => TryCast(2);

        inputActions.Disable();
    }

    void TryCast(int slot)
    {
        SpellData spell = (slot == 1) ? spellSlot1 : spellSlot2;

        if (spell == null) return;

        float lastTime = (slot == 1) ? lastCastTime1 : lastCastTime2;

        if (Time.time < lastTime + spell.cooldown)
            return;

        CastSpell(spell);

        if (slot == 1)
            lastCastTime1 = Time.time;
        else
            lastCastTime2 = Time.time;
    }

    void CastSpell(SpellData spell)
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector2 worldMouse = Camera.main.ScreenToWorldPoint(mousePos);

        Vector2 direction = (worldMouse - (Vector2)castPoint.position).normalized;

        if (spell.spellType == SpellType.Projectile)
        {
            GameObject proj = Instantiate(
                spell.projectilePrefab,
                castPoint.position,
                Quaternion.identity
            );

            proj.GetComponent<Projectile>().Init(direction, spell.speed, spell.damage);
        }
        else if (spell.spellType == SpellType.Laser)
        {
            FireLaser(spell, direction);
        }
    }

    void FireLaser(SpellData spell, Vector2 direction)
    {
        RaycastHit2D hit = Physics2D.Raycast(
            castPoint.position,
            direction,
            spell.range
        );

        Vector2 endPoint = castPoint.position + (Vector3)(direction * spell.range);

        if (hit.collider != null)
        {
            endPoint = hit.point;

            IDamageable dmg = hit.collider.GetComponent<IDamageable>();
            if (dmg != null)
            {
                dmg.TakeDamage(spell.damage);
            }
        }

        StartCoroutine(DrawLaser(castPoint.position, endPoint, spell.laserDuration));
    }

    IEnumerator DrawLaser(Vector2 start, Vector2 end, float duration)
    {
        LineRenderer lr = gameObject.AddComponent<LineRenderer>();

        lr.positionCount = 2;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);

        lr.startWidth = 0.1f;
        lr.endWidth = 0.1f;

        yield return new WaitForSeconds(duration);

        Destroy(lr);
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        SpellPickup pickup = other.GetComponent<SpellPickup>();
        if (pickup != null)
            nearbyPickup = pickup;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        SpellPickup pickup = other.GetComponent<SpellPickup>();
        if (pickup == nearbyPickup)
            nearbyPickup = null;
    }

    public void SwapSpell(SpellData newSpell)
    {
        // Replace slot 2 for now 
        spellSlot2 = newSpell;

        Debug.Log("Swapped to: " + newSpell.spellName);
    }
}