using System;
using UnityEngine;

public interface IDamageable
{
    void TakeDamage(float amount);
}

public class Health : MonoBehaviour, IDamageable
{
    public float maxHealth = 10f;
    private float currentHealth;

    public event Action<Health> OnDeath;

    private HitReaction hitReaction;
    private DeathEffect deathEffect;
    private bool isDead = false;

    void Awake()
    {
        currentHealth = maxHealth;
        hitReaction = GetComponent<HitReaction>();
        deathEffect = GetComponent<DeathEffect>();
    }

    public void TakeDamage(float amount)
    {
        if (isDead)
            return;

        currentHealth -= amount;

        Debug.Log(name + " took " + amount + " damage");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void TakeDamage(float amount, Vector2 hitDirection)
    {
        if (isDead)
            return;

        currentHealth -= amount;

        if (hitReaction != null)
        {
            hitReaction.PlayReaction(hitDirection);
        }

        Debug.Log(name + " took " + amount + " damage");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        OnDeath?.Invoke(this);

        if (deathEffect != null)
        {
            deathEffect.PlayDeath();
        }
        else
        {
            Destroy(gameObject);
        }
    }
}