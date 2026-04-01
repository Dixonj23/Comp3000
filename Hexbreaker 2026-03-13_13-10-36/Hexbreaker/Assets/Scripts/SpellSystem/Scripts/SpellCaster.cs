using System.Collections;
using UnityEditor.Experimental.GraphView;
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
    [SerializeField] private LineRenderer laserRenderer;

    private float lastCastTime1;
    private float lastCastTime2;

    void Awake()
    {
        inputActions = new PlayerInputActions();

        if (laserRenderer == null)
        {
            laserRenderer = gameObject.AddComponent<LineRenderer>();
        }

        laserRenderer.positionCount = 2;
        laserRenderer.startWidth = 0.1f;
        laserRenderer.endWidth = 0.1f;
        laserRenderer.enabled = false;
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
            SpawnProjectile(spell, direction);
        }
        else if (spell.spellType == SpellType.Laser)
        {
            FireLaser(spell, direction);
        }
        else if (spell.spellType == SpellType.ExplosiveProjectile)
        {
            SpawnExplosiveProjectile(spell, direction);
        }
        else if (spell.spellType == SpellType.Nova)
        {
            CastNova(spell);
        }
        else if (spell.spellType == SpellType.BounceProjectile)
        {
            SpawnBounceProjectile(spell, direction);
        }
    }

    void SpawnProjectile(SpellData spell, Vector2 direction)
    {
        GameObject proj = Instantiate(
                spell.projectilePrefab,
                castPoint.position,
                Quaternion.identity
            );

        proj.GetComponent<Projectile>().Init(direction, spell.speed, spell.damage, spell.damagePlayer);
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
                if (!spell.damagePlayer && hit.collider.CompareTag("Player"))
                    return;

                dmg.TakeDamage(spell.damage);
            }
        }

        StartCoroutine(DrawLaser(castPoint.position, endPoint, spell.laserDuration));
    }


    IEnumerator DrawLaser(Vector2 start, Vector2 end, float duration)
    {
        laserRenderer.enabled = true;

        laserRenderer.SetPosition(0, start);
        laserRenderer.SetPosition(1, end);

        yield return new WaitForSeconds(duration);

        laserRenderer.enabled = false;
    }


    void SpawnExplosiveProjectile(SpellData spell, Vector2 direction)
    {
        GameObject proj = Instantiate(
            spell.projectilePrefab,
            castPoint.position,
            Quaternion.identity
        );

        proj.GetComponent<ExplosiveProjectile>()
            .Init(direction, spell.speed, spell.damage, spell.damagePlayer, spell.castEffect);
    }


    void CastNova(SpellData spell)
    {
        if (spell.castEffect != null)
        {
            GameObject effect = Instantiate(
                spell.castEffect,
                castPoint.position,
                Quaternion.identity
            );

            Destroy(effect, 1f);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            castPoint.position,
            spell.range
        );

        foreach (var hit in hits)
        {
            if (!spell.damagePlayer && hit.CompareTag("Player"))
                continue;

            IDamageable dmg = hit.GetComponent<IDamageable>();

            if (dmg != null)
            {
                dmg.TakeDamage(spell.damage);
            }
        }
    }

    void SpawnBounceProjectile(SpellData spell, Vector2 direction)
    {
        GameObject proj = Instantiate(
            spell.projectilePrefab,
            castPoint.position,
            Quaternion.identity
        );

        proj.GetComponent<BounceProjectile>()
            .Init(direction, spell.speed, spell.damage, spell.damagePlayer);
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