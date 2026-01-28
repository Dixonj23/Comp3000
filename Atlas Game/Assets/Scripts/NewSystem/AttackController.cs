using UnityEngine;
using System.Collections;

public enum AttackPhase { Idle, WindUp, Active, Recovery }

public class AttackController : MonoBehaviour
{
    public Combatant self;
    public TargetingController targeting;
    public LayerMask hurtboxMask;

    public AttackData lightAttack;

    public AttackPhase phase { get; private set; } = AttackPhase.Idle;

    // prevents multi-hit in one swing
    private readonly System.Collections.Generic.HashSet<Combatant> _hitThisAttack = new();

    private void Reset()
    {
        self = GetComponent<Combatant>();
        targeting = GetComponent<TargetingController>();
    }

    private void Update()
    {
        if (phase != AttackPhase.Idle) return;
    }

    private IEnumerator DoAttack(AttackData atk)
    {
        phase = AttackPhase.WindUp;
        _hitThisAttack.Clear();

        yield return new WaitForSeconds(atk.windUp);

        phase = AttackPhase.Active;

        float t = 0f;
        while (t < atk.active)
        {
            TryHit(atk);
            t += Time.deltaTime;
            yield return null;
        }

        phase = AttackPhase.Recovery;
        yield return new WaitForSeconds(atk.recovery);

        phase = AttackPhase.Idle;
    }

    private void TryHit(AttackData atk)
    {
        Vector3 center = transform.TransformPoint(atk.hitboxOffset);
        Collider[] hits = Physics.OverlapSphere(center, atk.hitboxRadius, hurtboxMask, QueryTriggerInteraction.Ignore);

        foreach (var col in hits)
        {
            var hurtbox = col.GetComponent<LimbHurtbox>();
            if (!hurtbox || !hurtbox.manager) continue;

            var targetCombatant = hurtbox.manager.GetComponentInParent<Combatant>();
            if (!targetCombatant || targetCombatant == self) continue;
            if (_hitThisAttack.Contains(targetCombatant)) continue;

            _hitThisAttack.Add(targetCombatant);

            // limb targeting intent:
            LimbType intended = targeting != null ? targeting.selectedLimb : hurtbox.limbType;

            // If you want “must hit selected limb”, enforce it here:
            // if (hurtbox.limbType != intended) continue;

            ResolveHit(atk, targetCombatant, intended, wasBlocked: false, wasParried: false);
        }
    }

    private void ResolveHit(
        AttackData atk,
        Combatant target,
        LimbType limb,
        bool wasBlocked,
        bool wasParried)
    {
        // Weapon modifiers
        int hpDmg = atk.healthDamage;
        int poiseDmg = atk.poiseDamage;
        int limbDmg = atk.limbDamage;

        if (self.equippedWeapon != null && self.equippedWeapon.HasWeapon)
        {
            var w = self.equippedWeapon.data;
            hpDmg += w.bonusHealthDamage;
            poiseDmg += w.bonusPoiseDamage;
            limbDmg = Mathf.RoundToInt(limbDmg * w.limbDamageMultiplier);
        }

        var def = target.GetComponent<DefenseController>();

        if (def != null && def.state == DefenseState.Dodging) return;

        wasParried = def != null && def.state == DefenseState.ParryWindow;
        wasBlocked = def != null && def.state == DefenseState.Blocking;

        if (wasParried) { /* cancel attacker, stun attacker, big durability loss */ }
        else if (wasBlocked) { /* reduce hp dmg, apply poise to blocker, etc */ }

        // Apply effects (block/parry hooks later)
        target.ApplyHealth(hpDmg);
        target.ApplyPoise(poiseDmg);
        target.limbManager.ApplyDamage(limb, limbDmg);

        // Consume durability (simple version)
        if (self.equippedWeapon != null && self.equippedWeapon.HasWeapon)
        {
            int loss = wasParried ? self.equippedWeapon.data.durabilityLossOnParried
                    : wasBlocked ? self.equippedWeapon.data.durabilityLossOnBlocked
                    : self.equippedWeapon.data.durabilityLossOnHit;

            self.equippedWeapon.Consume(loss);
        }
    }

    public void OnLightAttack()
    {
        if (phase != AttackPhase.Idle) return;
        StartCoroutine(DoAttack(lightAttack));
    }


    private void OnDrawGizmosSelected()
    {
        if (lightAttack == null) return;
        Gizmos.DrawWireSphere(transform.TransformPoint(lightAttack.hitboxOffset), lightAttack.hitboxRadius);
    }
}
