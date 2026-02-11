using System;
using UnityEngine;

public enum DefenseState
{
    None,
    Blocking,
    ParryWindow
}

public class DefensiveController : MonoBehaviour
{
    public DefenseState CurrentState { get; private set; }
    public Transform facingTransform;

    [Header("Parry")]
    public float parryWindowDuration = 0.15f;

    float parryTimer;

    [Header("Directional Block")]
    [Range(0f, 180f)]
    public float blockAngle = 120f; // degrees (frontal cone)


    public bool isBlocking;
    Animator animator;
    int blockLayerIndex;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        blockLayerIndex = animator.GetLayerIndex("Block");
    }

    void Update()
    {
        if (CurrentState == DefenseState.ParryWindow)
        {
            parryTimer -= Time.deltaTime;
            if (parryTimer <= 0f)
                CurrentState = DefenseState.Blocking;
        }

    }

    public void StartBlock()
    {
        if (isBlocking)
            return;

        isBlocking = true;
        CurrentState = DefenseState.ParryWindow;
        parryTimer = parryWindowDuration;

        animator.SetLayerWeight(blockLayerIndex, 1f);
        animator.SetBool("IsBlocking", true);
    }

    public void EndBlock()
    {
        if (!isBlocking)
            return;

        isBlocking = false;
        CurrentState = DefenseState.None;

        animator.SetBool("IsBlocking", false);
        animator.SetLayerWeight(blockLayerIndex, 0f);
    }

    public void InterruptBlock()
    {
        // Visually drop block layer
        animator.SetBool("IsBlocking", false);
        animator.SetLayerWeight(blockLayerIndex, 0f);
    }


    public void PlayBlockHit()
    {
        animator.SetTrigger("BlockHit");
    }

}
