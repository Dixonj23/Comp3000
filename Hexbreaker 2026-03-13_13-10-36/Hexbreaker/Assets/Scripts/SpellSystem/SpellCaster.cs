using UnityEngine;
using UnityEngine.InputSystem;

public class SpellCaster : MonoBehaviour
{
    public SpellData currentSpell;

    public Transform castPoint;

    private PlayerInputActions inputActions;

    private float lastCastTime;

    void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    void OnEnable()
    {
        inputActions.Enable();
        inputActions.Player.Fire.performed += OnFire;
    }

    void OnDisable()
    {
        inputActions.Player.Fire.performed -= OnFire;
        inputActions.Disable();
    }

    void OnFire(InputAction.CallbackContext context)
    {
        TryCast();
    }

    void TryCast()
    {
        if (Time.time < lastCastTime + currentSpell.cooldown)
            return;

        CastSpell();
        lastCastTime = Time.time;
    }

    void CastSpell()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector2 worldMouse = Camera.main.ScreenToWorldPoint(mousePos);

        Vector2 direction = (worldMouse - (Vector2)castPoint.position).normalized;

        GameObject proj = Instantiate(
            currentSpell.projectilePrefab,
            castPoint.position,
            Quaternion.identity
        );

        proj.GetComponent<Projectile>().Init(
            direction,
            currentSpell.speed,
            currentSpell.damage
        );
    }
}