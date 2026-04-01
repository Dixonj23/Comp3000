using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed;
    public float damage;

    private Vector2 direction;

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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IDamageable dmg = collision.GetComponent<IDamageable>();

        if (dmg != null)
        {
            if (!damagePlayer && collision.GetComponent<Collider>().CompareTag("Player"))
                return;

            dmg.TakeDamage(damage);
        }


        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}