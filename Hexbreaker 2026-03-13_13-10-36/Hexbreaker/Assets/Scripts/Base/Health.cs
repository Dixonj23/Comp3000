using System;
using UnityEngine;

public interface IDamageable
{
    void TakeDamage(float amount);
}

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 10f;
    private float currentHealth;
    private bool isDead = false;
    private bool isInvulnerable = false;

    private HitReaction hitReaction;
    private DeathEffect deathEffect;

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public float NormalizedHealth => maxHealth <= 0f ? 0f : currentHealth / maxHealth;

    public event Action<Health> OnDeath;
    public event Action<float, float> OnHealthChanged;

    private void Awake()
    {
        currentHealth = maxHealth;
        hitReaction = GetComponent<HitReaction>();
        deathEffect = GetComponent<DeathEffect>();
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void SetInvulnerable(bool value)
    {
        isInvulnerable = value;
    }

    public void TakeDamage(float amount)
    {
        if (isDead || isInvulnerable)
            return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        //Debug.Log(name + " took " + amount + " damage");

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void TakeDamage(float amount, Vector2 hitDirection)
    {
        if (isDead || isInvulnerable)
            return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        if (hitReaction != null)
        {
            hitReaction.PlayReaction(hitDirection);
        }

        //Debug.Log(name + " took " + amount + " damage");

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead)
            return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        OnDeath?.Invoke(this);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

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