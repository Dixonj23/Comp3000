using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public enum DamageStage { 
    Healthy, 
    Crippled,
    Bruised,
    Wounded, 
    Destroyed}

public enum DamageType
{
    Bludgeoning,
    Piercing,
    Slashing
}

public struct HitData
{
    public string sectionId;
    public float damage;
    public DamageType damageType;
}



public class BodyHealth : MonoBehaviour
{
    public BodyPlan plan;
    //public RagdollHandler limbRagdoll;
    public class SectionState
    {
        public SectionDef def;
        public float health;
        public DamageStage stage;

        // Track damage accumulated by type
        public float bludgeoningDamage;
        public float slashingDamage;
        public float piercingDamage;
    }

    public Dictionary<string, SectionState> sections = new();

    public event Action<string, DamageStage> OnSectionStageChanged;



    void Start()
    {
        foreach (var s in plan.sections)
        {
            var st = new SectionState
            {
                def = s,
                health = s.maxHealth,
                stage = DamageStage.Healthy
            };
            sections.Add(s.id, st);
        }
    }

    public void ApplyHit(HitData hit)
    {
        ApplyHit(hit.sectionId, hit.damage, hit.damageType);
    }

    public void ApplyHit(string sectionID, float damage, DamageType type)
    {
        if (!sections.TryGetValue(sectionID, out var sec)) return;

        sec.health = Mathf.Max(0, sec.health - damage);

        //track accumulated damage
        switch (type)
        {
            case DamageType.Bludgeoning:
                sec.bludgeoningDamage += damage;
                break;
            case DamageType.Piercing:
                sec.piercingDamage += damage;
                break;
            case DamageType.Slashing:
                sec.slashingDamage += damage;
                break;  
        }

        UpdateLimbStage(sectionID);
    }

    void UpdateLimbStage(string sectionID)
    {
        if (!sections.TryGetValue(sectionID, out var sec)) return;
        
        float pct = sec.health / sec.def.maxHealth;

        //stage based on hp percent
        DamageStage newStage = DamageStage.Healthy;
        if (pct <= sec.def.crippled)
        {
            newStage = DamageStage.Crippled;
          
        }
        else if (pct <= sec.def.wounded)
        {
            newStage = DamageStage.Wounded;
        }
        else if (pct <= sec.def.bruised)
        {
            newStage = DamageStage.Bruised;
        }

        if (sec.health == 0)
        {
            newStage = DamageStage.Destroyed;
            //limbRagdoll.ActivateLimbRagdoll(sectionID);
            //limbRagdoll.DisableLimbAnimation(sectionID);
        }
            

        // set new stage
        if (newStage != sec.stage)
        {
            sec.stage = newStage;
            OnSectionStageChanged?.Invoke(sectionID, newStage);
        }
    }

    void OnDrawGizmos()
    {
        if (sections == null) return;

        Gizmos.color = Color.yellow;

        foreach (var pair in sections)
        {
            var sectionId = pair.Key;
            var state = pair.Value;

            Transform t = GetSectionTransform(sectionId);
            if (!t) continue;

            // Display text above the collider/bone
            #if UNITY_EDITOR
            Handles.Label(
                t.position + Vector3.up * 0.1f,
                $"{sectionId}\nHP: {state.health}\n{state.stage}"
            );
            #endif
        }
    }

    Transform GetSectionTransform(string id)
    {
        // Look for a hitbox with matching sectionId
        foreach (var tag in GetComponentsInChildren<BodySectionTag>())
        {
            if (tag.sectionId == id)
                return tag.transform;
        }
        return null;
    }
}
