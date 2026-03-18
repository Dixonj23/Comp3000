using UnityEngine;
using System.Collections;

public class ChargerEnemy : MonoBehaviour
{
    private bool interrupted;
    private bool isCharging;

    private Vector2 chargeDirection;
    private Vector2 chargeTargetPosition;

    public float chargeSpeed = 10f;
    public float chargeDistance = 8f;
    public float windupTime = 1f;
    public float cooldown = 2f;

    [Header("Warning Visual")]
    public Color normalColor = Color.yellow;
    public Color warningColor = Color.red;

    [Range(0f, 1f)]
    public float dangerThreshold = 0.7f;
    public LineRenderer warningLine;

    [Header("Damage")]
    public float contactDamage = 10f;

    private Transform player;
    private Rigidbody2D rb;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();

        StartCoroutine(BehaviourLoop());
    }

    IEnumerator BehaviourLoop()
    {
        while (true)
        {
            yield return StartCoroutine(Windup());
            yield return StartCoroutine(Charge());

            yield return new WaitForSeconds(0.5f); // recovery pause
            yield return new WaitForSeconds(cooldown);
        }
    }

    void Update()
    {
        if (!isCharging)
            RotateTowardsPlayer();
    }

    IEnumerator Windup()
    {
        float timer = 0f;

        warningLine.enabled = true;

        while (timer < windupTime)
        {
            chargeDirection = (player.position - transform.position).normalized;
            chargeTargetPosition = (Vector2)transform.position + chargeDirection * chargeDistance;

            warningLine.SetPosition(0, rb.position);
            warningLine.SetPosition(1, chargeTargetPosition);

            //switch based on time
            float progress = timer / windupTime;

            if (progress >= dangerThreshold)
            {
                warningLine.startColor = warningColor;
                warningLine.endColor = warningColor;
            }
            else
            {
                warningLine.startColor = normalColor;
                warningLine.endColor = normalColor;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        warningLine.enabled = false;
    }

    void RotateTowards(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rb.MoveRotation(angle);
    }

    void RotateTowardsPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        rb.MoveRotation(angle);
    }

    IEnumerator Charge()
    {
        isCharging = true;
        interrupted = false;

        while (!interrupted &&
               Vector2.Distance(rb.position, chargeTargetPosition) > 0.05f)
        {
            Vector2 newPos = Vector2.MoveTowards(
                rb.position,
                chargeTargetPosition,
                chargeSpeed * Time.deltaTime
            );

            rb.MovePosition(newPos);
            RotateTowards(chargeDirection);

            yield return null;
        }

        isCharging = false;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isCharging) return;

        IDamageable dmg = collision.collider.GetComponent<IDamageable>();

        if (dmg != null)
        {
            dmg.TakeDamage(contactDamage);
        }

        interrupted = true; //stop charge
    }
}