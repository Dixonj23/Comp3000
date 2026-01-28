using UnityEngine;

public enum DefenseState { None, Blocking, ParryWindow, Dodging }

public class DefenseController : MonoBehaviour
{
    public DefenseState state { get; private set; } = DefenseState.None;

    [Header("Parry")]
    public float parryWindow = 0.12f;

    private float _parryTimer;

    public void OnBlock(bool held)
    {
        state = held ? DefenseState.Blocking : DefenseState.None;
    }

    public void OnParry()
    {
        state = DefenseState.ParryWindow;
        _parryTimer = parryWindow;
    }

    public void OnDodge()
    {
        state = DefenseState.Dodging;
        Invoke(nameof(EndDodge), 0.18f);
    }

    private void Update()
    {
        if (state == DefenseState.ParryWindow)
        {
            _parryTimer -= Time.deltaTime;
            if (_parryTimer <= 0f) state = DefenseState.None;
        }
    }

    private void EndDodge()
    {
        if (state == DefenseState.Dodging) state = DefenseState.None;
    }
}
