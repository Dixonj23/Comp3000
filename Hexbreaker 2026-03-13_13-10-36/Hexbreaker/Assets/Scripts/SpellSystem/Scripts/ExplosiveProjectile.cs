using UnityEngine;

public class ExplosiveProjectile : MonoBehaviour
{
    float speed;
    float damage;
    Vector2 direction;

    public float explosionRadius = 2f;
    [SerializeField] GameObject explosionEffect;
    bool damagePlayer;
    public void Init(Vector2 dir, float spd, float dmg, bool canDamagePlayer, GameObject explosion)
    {
        direction = dir;
        speed = spd;
        damage = dmg;
        damagePlayer = canDamagePlayer;
        explosionEffect = explosion;
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (explosionEffect != null)
        {
            GameObject effect = Instantiate(
                explosionEffect,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, 1f);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            explosionRadius
        );

        foreach (var hit in hits)
        {
            IDamageable dmg = hit.GetComponent<IDamageable>();
            if (dmg != null)
            {
                if (!damagePlayer && collision.collider.CompareTag("Player"))
                    return;

                dmg.TakeDamage(damage);
            }
        }

        Destroy(gameObject);
    }
}