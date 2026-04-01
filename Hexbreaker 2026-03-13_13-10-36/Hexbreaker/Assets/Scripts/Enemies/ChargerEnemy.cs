using System.Collections;
using UnityEngine;

public class ChargerEnemy : EnemyBase
{
    private enum ChargerState
    {
        Idle,
        Windup,
        Charging,
        Recover
    }

    [Header("Charge Settings")]
    [SerializeField] private float chargeDistance = 6f;
    [SerializeField] private float chargeSpeed = 12f;
    [SerializeField] private float windupTime = 1.0f;
    [SerializeField] private float recoveryTime = 1.0f;

    [Header("Warning Line")]
    [SerializeField] private LineRenderer warningLine;
    [SerializeField] private Color normalColor = Color.yellow;
    [SerializeField] private Color dangerColor = Color.red;

    private ChargerState currentState = ChargerState.Idle;

    private Vector2 chargeDirection;
    private Vector2 chargeTarget;

    protected override void Update()
    {
        base.Update();

        switch (currentState)
        {
            case ChargerState.Idle:

                if (CanSeePlayer())
                {
                    StartCoroutine(Windup());
                }

                break;

            case ChargerState.Windup:

                if (CanSeePlayer())
                {
                    RotateTowards(DirectionToPlayer());
                }

                break;
        }
    }

    IEnumerator Windup()
    {
        currentState = ChargerState.Windup;

        float timer = 0f;

        warningLine.enabled = true;

        while (timer < windupTime)
        {
            if (!CanSeePlayer())
            {
                warningLine.enabled = false;
                currentState = ChargerState.Idle;
                yield break;
            }

            chargeDirection = DirectionToPlayer();
            chargeTarget = (Vector2)transform.position + chargeDirection * chargeDistance;

            warningLine.SetPosition(0, transform.position);
            warningLine.SetPosition(1, chargeTarget);

            float progress = timer / windupTime;

            if (progress > 0.7f)
                SetLineColor(dangerColor);
            else
                SetLineColor(normalColor);

            timer += Time.deltaTime;
            yield return null;
        }

        warningLine.enabled = false;

        StartCoroutine(Charge());
    }

    IEnumerator Charge()
    {
        currentState = ChargerState.Charging;

        float angle = Mathf.Atan2(chargeDirection.y, chargeDirection.x) * Mathf.Rad2Deg;
        rb.MoveRotation(angle);

        while (Vector2.Distance(rb.position, chargeTarget) > 0.1f)
        {
            Vector2 newPos = Vector2.MoveTowards(
                rb.position,
                chargeTarget,
                chargeSpeed * Time.deltaTime
            );

            rb.MovePosition(newPos);

            yield return null;
        }

        StartCoroutine(Recover());
    }

    IEnumerator Recover()
    {
        currentState = ChargerState.Recover;

        rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(recoveryTime);

        currentState = ChargerState.Idle;
    }

    private void SetLineColor(Color color)
    {
        warningLine.startColor = color;
        warningLine.endColor = color;
    }

    protected override void OnCollisionEnter2D(Collision2D collision)
    {
        base.OnCollisionEnter2D(collision);

        if (currentState == ChargerState.Charging)
        {
            StopAllCoroutines();
            StartCoroutine(Recover());
        }
    }
}