using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BlockResult
{
    None,
    Blocked,
    Parried,
    BlockBroken
}


public class BlockParryController : MonoBehaviour
{
    [Header("Capabilities")]
    public bool canBlock = true;
    public bool canParry = true;

    [Header("Block Settings")]
    [Range(0f, 1f)]
    public float blockDamageMultiplier = 0.4f;

    [Header("Block Break")]
    public bool canBeBlockBroken = true;
    [SerializeField] string blockBreakState = "Block_Break";
    [SerializeField] float blockBreakDuration = 0.6f;

    [Header("Parry Settings")]
    public float parryWindow = 0.15f;

    [Header("Animation")]
    [SerializeField] AnimatorManager animatorManager;
    Animator animator;
    [SerializeField] string blockLayerName = "Block";
    [SerializeField] string blockLoopState = "Block_Loop";
    [SerializeField] string blockHitState = "Block_Hit";

    [Header("Blend Settings")]
    [SerializeField] float blockBlendInTime = 0.15f;
    [SerializeField] float blockBlendOutTime = 0.1f;


    [Header("State")]
    int blockLayer;
    public bool isBlocking;
    float blockStartTime;

    private void Awake()
    {
        animator = animatorManager.animator;

        blockLayer = animator.GetLayerIndex(blockLayerName);
    }

    Coroutine blendRoutine;

    void StartBlend(float targetWeight, float duration)
    {
        if (blendRoutine != null)
            StopCoroutine(blendRoutine);

        blendRoutine = StartCoroutine(BlendLayerWeight(targetWeight, duration));
    }
    
    IEnumerator BlendLayerWeight(float target, float duration)
    {
        float start = animator.GetLayerWeight(blockLayer);
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            animator.SetLayerWeight(blockLayer, Mathf.Lerp(start, target, t));
            yield return null;
        }

        animator.SetLayerWeight(blockLayer, target);
    }


    public void StartBlock()
    {
        if (!canBlock || isBlocking)
            return;

        isBlocking = true;
        blockStartTime = Time.time;

        animator.Play(blockLoopState, blockLayer, 0f);
        StartBlend(1f, blockBlendInTime);
    }

    public void EndBlock()
    {
        isBlocking = false;
        StartBlend(0f, blockBlendOutTime);
    }

    public BlockResult EvaluateHit(Vector3 hitSourcePosition, AttackData attack)
    {
        if (!isBlocking)
            return BlockResult.None;

        if (canBeBlockBroken && attack.breaksBlock)
        {
            TriggerBlockBreak();
            return BlockResult.BlockBroken;
        }

        CombatResourceController resource = GetComponent<CombatResourceController>();

        if (canParry && Time.time - blockStartTime <= parryWindow)
        {
            if (resource)
                resource.Gain(15f);

            return BlockResult.Parried;
        }

        animator.Play(blockHitState, blockLayer, 0f);
        if (resource)
            resource.Gain(2f);
        return BlockResult.Blocked;
    }

    public float ModifyIncomingDamage(float baseDamage)
    {
        return baseDamage * blockDamageMultiplier;
    }

    void TriggerBlockBreak()
    {
        isBlocking = false;

        if (blendRoutine != null)
            StopCoroutine(blendRoutine);

        animator.SetLayerWeight(blockLayer, 1f);

        animator.Play(blockBreakState, blockLayer, 0f);

        StartCoroutine(BlockBreakRecovery());
    }

    IEnumerator BlockBreakRecovery()
    {
        yield return new WaitForSeconds(blockBreakDuration);

        // Now blend out smoothly
        StartBlend(0f, blockBlendOutTime);
    }
}
