using System.Collections;
using UnityEngine;

public class InjuryXRayFlash : MonoBehaviour
{
    public BodyHealth health;
    public SkinnedMeshRenderer renderer;
    public float flashDuration = 0.25f;
    public float flashRadius = 0.35f;

    // Assign these to your bone transforms
    public Transform leftArmBone;
    public Transform rightArmBone;
    public Transform leftLegBone;
    public Transform rightLegBone;
    public Transform headBone;
    public Transform torsoBone;

    MaterialPropertyBlock mpb;

    void Start()
    {
        mpb = new MaterialPropertyBlock();
        health.OnSectionStageChanged += FlashLimb;
    }

    void FlashLimb(string sectionId, DamageStage stage)
    {
        Transform bone = sectionId switch
        {
            "LeftArm" => leftArmBone,
            "RightArm" => rightArmBone,
            "LeftLeg" => leftLegBone,
            "RightLeg" => rightLegBone,
            "Head" => headBone,
            "Torso" => torsoBone,
            _ => null
        };

        if (bone != null)
            StartCoroutine(DoFlash(bone));
    }

    IEnumerator DoFlash(Transform bone)
    {
        float timer = 0f;

        while (timer < flashDuration)
        {
            timer += Time.deltaTime;
            float strength = 1f - (timer / flashDuration);

            renderer.GetPropertyBlock(mpb);
            mpb.SetVector("_FlashOrigin", bone.position);
            mpb.SetFloat("_FlashStrength", strength);
            mpb.SetFloat("_FlashRadius", flashRadius);
            renderer.SetPropertyBlock(mpb);
            Debug.Log(bone.name + " flash at " + bone.position);
            Debug.Log(mpb.GetVector("_FlashOrigin"));

            yield return null;
        }

        // Reset
        renderer.GetPropertyBlock(mpb);
        mpb.SetFloat("_FlashStrength", 0);
        renderer.SetPropertyBlock(mpb);
    }
}
