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
    [SerializeField] private LineRenderer laserRenderer;

    [Header("Pickups")]
    private SpellPickup nearbyPickup;

    [Header("Pickup Settings")]
    [SerializeField] private GameObject spellPickupPrefab;
    [SerializeField] private Vector3 droppedPickupOffset = new Vector3(0.4f, 0f, 0f);

    private PlayerInputActions inputActions;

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

    private void OnEnable()
    {
        inputActions.Enable();

        inputActions.Player.FireLeft.performed += OnFireLeft;
        inputActions.Player.FireRight.performed += OnFireRight;
        inputActions.Player.PickupSlot1.performed += OnPickupSlot1;
        inputActions.Player.PickupSlot2.performed += OnPickupSlot2;
    }

    private void OnDisable()
    {
        inputActions.Player.FireLeft.performed -= OnFireLeft;
        inputActions.Player.FireRight.performed -= OnFireRight;
        inputActions.Player.PickupSlot1.performed -= OnPickupSlot1;
        inputActions.Player.PickupSlot2.performed -= OnPickupSlot2;

        inputActions.Disable();
    }

    private void OnFireLeft(InputAction.CallbackContext ctx)
    {
        TryCast(1);
    }

    private void OnFireRight(InputAction.CallbackContext ctx)
    {
        TryCast(2);
    }

    private void OnPickupSlot1(InputAction.CallbackContext ctx)
    {
        if (nearbyPickup != null)
            nearbyPickup.PickupIntoSlot(this, 1);
    }

    private void OnPickupSlot2(InputAction.CallbackContext ctx)
    {
        if (nearbyPickup != null)
            nearbyPickup.PickupIntoSlot(this, 2);
    }

    public SpellData ReplaceSpellInSlot(int slotIndex, SpellData newSpell)
    {
        if (newSpell == null)
            return null;

        SpellData replacedSpell = null;

        if (slotIndex == 1)
        {
            replacedSpell = spellSlot1;
            spellSlot1 = newSpell;
        }
        else if (slotIndex == 2)
        {
            replacedSpell = spellSlot2;
            spellSlot2 = newSpell;
        }

        Debug.Log($"Placed {newSpell.spellName} into slot {slotIndex}");
        return replacedSpell;
    }

    public void SpawnSpellPickup(SpellData spellToDrop, Vector3 worldPosition)
    {
        if (spellPickupPrefab == null || spellToDrop == null)
            return;

        Vector3 spawnPos = worldPosition + droppedPickupOffset;

        GameObject pickupObj = Instantiate(
            spellPickupPrefab,
            spawnPos,
            Quaternion.identity
        );

        SpellPickup pickup = pickupObj.GetComponent<SpellPickup>();
        if (pickup != null)
        {
            pickup.spell = spellToDrop;
            pickup.RefreshDisplay();
        }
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

    private bool ShouldDamageTarget(SpellData spell, Collider2D target)
    {
        if (spell.canDamageCaster)
            return true;

        return target.gameObject != gameObject &&
               target.transform.root.gameObject != transform.root.gameObject;
    }

    private Vector2 GetSpawnPosition(SpellData spell, Vector2 direction)
    {
        return (Vector2)castPoint.position + direction * spell.spawnOffset;
    }

    void SpawnProjectile(SpellData spell, Vector2 direction)
    {
        Vector2 spawnPos = GetSpawnPosition(spell, direction);

        GameObject proj = Instantiate(
            spell.projectilePrefab,
            spawnPos,
            Quaternion.identity
        );

        proj.GetComponent<Projectile>()
            .Init(direction, spell.speed, spell.damage, spell.canDamageCaster, gameObject);
    }

    private bool laserActive = false;
    private void FireLaser(SpellData spell, Vector2 direction)
    {
        if (!laserActive)
        {
            StartCoroutine(PlayerLaserRoutine(spell));
        }
    }

    private Vector2 GetMouseDirection()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector2 worldMouse = Camera.main.ScreenToWorldPoint(mousePos);

        return (worldMouse - (Vector2)castPoint.position).normalized;
    }

    private IEnumerator PlayerLaserRoutine(SpellData spell)
    {
        laserActive = true;

        Vector2 lockedDirection = GetMouseDirection();
        Vector2 lockedStart = GetSpawnPosition(spell, lockedDirection);
        Vector2 lockedEnd = lockedStart + lockedDirection * spell.range;

        if (spell.telegraphLaser)
        {
            laserRenderer.enabled = true;
            laserRenderer.startColor = spell.telegraphColor;
            laserRenderer.endColor = spell.telegraphColor;
            laserRenderer.startWidth = spell.telegraphWidth;
            laserRenderer.endWidth = spell.telegraphWidth;

            float timer = 0f;

            while (timer < spell.telegraphTime)
            {
                Vector2 direction = GetMouseDirection();
                Vector2 startPoint = GetSpawnPosition(spell, direction);

                RaycastHit2D[] hits = Physics2D.RaycastAll(
                    startPoint,
                    direction,
                    spell.range
                );

                Vector2 endPoint = startPoint + direction * spell.range;

                for (int i = 0; i < hits.Length; i++)
                {
                    if (ShouldIgnoreLaserHit(spell, hits[i].collider))
                        continue;

                    endPoint = hits[i].point;
                    break;
                }

                laserRenderer.SetPosition(0, startPoint);
                laserRenderer.SetPosition(1, endPoint);

                lockedDirection = direction;
                lockedStart = startPoint;
                lockedEnd = endPoint;

                timer += Time.deltaTime;
                yield return null;
            }
        }

        laserRenderer.enabled = true;
        laserRenderer.startColor = spell.laserColor;
        laserRenderer.endColor = spell.laserColor;
        laserRenderer.startWidth = spell.laserWidth;
        laserRenderer.endWidth = spell.laserWidth;
        laserRenderer.SetPosition(0, lockedStart);
        laserRenderer.SetPosition(1, lockedEnd);

        RaycastHit2D[] damageHits = Physics2D.RaycastAll(
            lockedStart,
            lockedDirection,
            spell.range
        );

        for (int i = 0; i < damageHits.Length; i++)
        {
            if (ShouldIgnoreLaserHit(spell, damageHits[i].collider))
                continue;

            IDamageable dmg = damageHits[i].collider.GetComponentInParent<IDamageable>();
            if (dmg is Health health)
            {
                health.TakeDamage(spell.damage, lockedDirection);
            }
            else
            {
                dmg.TakeDamage(spell.damage);
            }

            break;
        }

        yield return new WaitForSeconds(spell.laserDuration);

        laserRenderer.enabled = false;
        laserActive = false;
    }

    private bool IsCasterCollider(Collider2D col)
    {
        return col.gameObject == gameObject ||
               col.transform.root.gameObject == transform.root.gameObject;
    }

    private bool ShouldIgnoreLaserHit(SpellData spell, Collider2D col)
    {
        if (col == null)
            return true;

        if (col.gameObject.layer == LayerMask.NameToLayer("RoomTrigger"))
            return true;

        if (!spell.canDamageCaster && IsCasterCollider(col))
            return true;

        return false;
    }

    void SpawnExplosiveProjectile(SpellData spell, Vector2 direction)
    {
        Vector2 spawnPos = GetSpawnPosition(spell, direction);

        GameObject proj = Instantiate(
            spell.projectilePrefab,
            spawnPos,
            Quaternion.identity
        );

        proj.GetComponent<ExplosiveProjectile>()
            .Init(direction, spell.speed, spell.damage, spell.canDamageCaster, gameObject, spell.castEffect);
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
            if (!ShouldDamageTarget(spell, hit))
                continue;

            IDamageable dmg = hit.GetComponentInParent<IDamageable>();
            if (dmg != null)
            {
                Vector2 knockbackDir = ((Vector2)hit.transform.position - (Vector2)castPoint.position).normalized;

                if (dmg is Health health)
                {
                    health.TakeDamage(spell.damage, knockbackDir);
                }
                else
                {
                    dmg.TakeDamage(spell.damage);
                }
            }
        }
    }

    void SpawnBounceProjectile(SpellData spell, Vector2 direction)
    {
        Vector2 spawnPos = GetSpawnPosition(spell, direction);

        GameObject proj = Instantiate(
            spell.projectilePrefab,
            spawnPos,
            Quaternion.identity
        );

        proj.GetComponent<BounceProjectile>()
            .Init(direction, spell.speed, spell.damage, spell.canDamageCaster, gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        SpellPickup pickup = other.GetComponent<SpellPickup>();
        if (pickup != null)
        {
            nearbyPickup = pickup;
            nearbyPickup.ShowPrompt(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        SpellPickup pickup = other.GetComponent<SpellPickup>();
        if (pickup == nearbyPickup && nearbyPickup != null)
        {
            nearbyPickup.ShowPrompt(false);
            nearbyPickup = null;
        }
    }

    public void SwapSpell(SpellData newSpell)
    {
        spellSlot2 = newSpell;
        Debug.Log("Swapped to: " + newSpell.spellName);
    }
}