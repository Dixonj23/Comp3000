using UnityEngine;

public class BounceProjectile : MonoBehaviour
{
    Vector2 direction;
    float speed;
    float damage;

    int bounces = 3;
    bool damagePlayer;

    public void Init(Vector2 dir, float spd, float dmg, bool canDamagePlayer)
    {
        direction = dir;
        speed = spd;
        damage = dmg;
        damagePlayer = canDamagePlayer;
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        IDamageable dmg = collision.collider.GetComponent<IDamageable>();

        if (dmg != null)
        {
            if (!damagePlayer && collision.collider.CompareTag("Player"))
                return;

            dmg.TakeDamage(damage);
        }

        direction = Vector2.Reflect(direction, collision.contacts[0].normal);

        bounces--;

        if (bounces <= 0)
            Destroy(gameObject);
    }
}