using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class InjuryXRayFlash : MonoBehaviour
{
    public BodyHealth health;
    public Renderer[] renderers;
    public float flashDuration = 0.25f;
    public float flashRadius = 0.35f;

    Dictionary<string, Transform> damagedLimbs = new();
    Dictionary<string, Color> limbColors = new();

    public Transform leftArmHit;
    public Transform rightArmHit;
    public Transform leftForearmHit;
    public Transform rightForearmHit;

    public Transform leftHandHit;
    public Transform rightHandHit;

    public Transform leftThighHit;
    public Transform rightThighHit;
    public Transform leftShinHit;
    public Transform rightShinHit;

    public Transform leftFootHit;
    public Transform rightFootHit;

    public Transform headHit;
    public Transform torsoHit;
    public Transform hipHit;

    MaterialPropertyBlock mpb;

    Dictionary<string, float> limbRadius = new Dictionary<string, float>()
{
    { "Head",          0.25f },
    { "Torso",         0.35f },
    { "LeftArm",       0.30f },
    { "RightArm",      0.30f },
    { "LeftForeArm",   0.15f },
    { "RightForeArm",  0.15f },
    { "LeftHand",      0.18f },
    { "RightHand",     0.18f },
    { "LeftLegUpper",  0.25f },
    { "RightLegUpper", 0.20f },
    { "LeftLegLower",  0.20f }, 
    { "RightLegLower", 0.25f },
    { "LeftFoot",      0.15f },
    { "RightFoot",     0.15f },
};

    Dictionary<DamageStage, Color> stageColors = new Dictionary<DamageStage, Color>()
{
    { DamageStage.Healthy,   new Color(1f,1f,1f) },           // white
    { DamageStage.Bruised,   new Color(2.5f, 2.0f, 0f) },    // yellow
    { DamageStage.Wounded,   new Color(3.5f, 0.5f, 0f) },    // orange
    { DamageStage.Crippled,  new Color(4.0f, 0f, 0f) },      // red
    { DamageStage.Destroyed, new Color(2f, 4f, 8f) },        // blue/white electric
};


    void Start()
    {
        mpb = new MaterialPropertyBlock();
        health.OnSectionStageChanged += FlashLimb;


    }

    void FlashLimb(string sectionId, DamageStage stage)
    {
        Transform hitPos = sectionId switch
        {
            "LeftArm" => leftArmHit,
            "RightArm" => rightArmHit,
            "LeftForeArm" => leftForearmHit,
            "RightForeArm" => rightForearmHit,
            "LeftHand" => leftHandHit,
            "RightHand" => rightHandHit,
            "LeftLegUpper" => leftThighHit,
            "RightLegUpper" => rightThighHit,
            "LeftLegLower" => leftShinHit,     
            "RightLegLower" => rightShinHit,
            "LeftFoot" => leftFootHit,
            "RightFoot" => rightFootHit,
            "Head" => headHit,
            "Torso" => torsoHit,
            "Hips" => hipHit,
            _ => null
        };


        if (hitPos == null)
        {
            Debug.LogWarning($"Hit transform missing for {sectionId}");
            return;
        }

        float radius = limbRadius.TryGetValue(sectionId, out float r) ? r : 0.3f;
        Color color = stageColors.TryGetValue(stage, out Color c) ? c : Color.white;


        damagedLimbs[sectionId] = hitPos;
        limbColors[sectionId] = color;

        StartCoroutine(DoFlash(hitPos, radius, color));
    }

   

    IEnumerator DoFlash(Transform hitPos, float radius, Color color)
    {
        float timer = 0f;

        while (timer < flashDuration)
        {
            timer += Time.deltaTime;
            float strength = 1f - (timer / flashDuration);


            foreach (var r in renderers)
            {
                float scale = Mathf.Max(
                    hitPos.lossyScale.x,
                    hitPos.lossyScale.y,
                    hitPos.lossyScale.z
                );

                r.GetPropertyBlock(mpb);
                mpb.SetVector("_FlashOrigin", hitPos.position);
                mpb.SetFloat("_FlashStrength", strength);
                mpb.SetFloat("_FlashRadius", radius * scale);
                mpb.SetColor("_FlashColor", color);
                r.SetPropertyBlock(mpb);
                //Debug.Log(hitPos.name + " flash at " + hitPos.position);


            }

            yield return null;
        }

        // Reset
        foreach (var r in renderers)
        {
            r.GetPropertyBlock(mpb);
            mpb.SetFloat("_FlashStrength", 0);
            r.SetPropertyBlock(mpb);
        }
    }

    void Update()
    {
        foreach (var re in renderers)
        {
            re.GetPropertyBlock(mpb);

            // Reset glow first
            mpb.SetFloat("_FlashStrength", 0f);

            foreach (var pair in damagedLimbs)
            {
                var sectionId = pair.Key;
                var hitPos = pair.Value;
                var color = limbColors[sectionId];

                float radius = limbRadius.TryGetValue(sectionId, out float r) ? r : 0.3f;

                float scale = Mathf.Max(
                    hitPos.lossyScale.x,
                    hitPos.lossyScale.y,
                    hitPos.lossyScale.z
                );

                // IMPORTANT: accumulate instead of overwrite
                mpb.SetVector("_FlashOrigin", hitPos.position);
                mpb.SetFloat("_FlashStrength", 0.35f);
                mpb.SetFloat("_FlashRadius", radius * scale);
                mpb.SetColor("_FlashColor", color);
            }

            re.SetPropertyBlock(mpb);
        }
    }
}
