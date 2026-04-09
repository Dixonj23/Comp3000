using System.Collections.Generic;
using UnityEngine;

public class LimbDetachSystem : MonoBehaviour
{
    [System.Serializable]
    public class LimbDropEntry
    {
        public string sectionId;
        public SkinnedMeshRenderer attachedMesh;
        public GameObject dropPrefab;
        public Transform spawnPoint;
        public List<string> childSections = new();
    }

    [SerializeField] BodyHealth bodyHealth;
    [SerializeField] List<LimbDropEntry> entries = new();

    readonly Dictionary<string, LimbDropEntry> lookup = new();
    readonly HashSet<string> removedSections = new();

    readonly Dictionary<string, BodySectionTag> sectionTags = new();

    void Awake()
    {
        if (bodyHealth == null)
            bodyHealth = GetComponent<BodyHealth>();

        foreach (var entry in entries)
        {
            if (!string.IsNullOrWhiteSpace(entry.sectionId))
                lookup[entry.sectionId] = entry;
        }

        foreach (var tag in GetComponentsInChildren<BodySectionTag>(true))
        {
            if (!sectionTags.ContainsKey(tag.sectionId))
                sectionTags.Add(tag.sectionId, tag);
        }
    }

    void OnEnable()
    {
        if (bodyHealth != null)
            bodyHealth.OnSectionStageChanged += HandleSectionStageChanged;
    }

    void OnDisable()
    {
        if (bodyHealth != null)
            bodyHealth.OnSectionStageChanged -= HandleSectionStageChanged;
    }

    void HandleSectionStageChanged(string sectionId, DamageStage stage)
    {
        if (stage != DamageStage.Destroyed)
            return;

        RemoveSectionRecursive(sectionId);
    }

    void RemoveSectionRecursive(string sectionId)
    {
        if (removedSections.Contains(sectionId))
            return;

        if (!lookup.TryGetValue(sectionId, out var entry))
            return;

        removedSections.Add(sectionId);

        DropEntry(entry);

        foreach (string child in entry.childSections)
        {
            RemoveSectionRecursive(child);
        }
    }

    void DropEntry(LimbDropEntry entry)
    {
        if (entry.attachedMesh != null)
        {
            GameObject limbObject = entry.attachedMesh.gameObject;

            Vector3 spawnPos = entry.spawnPoint != null
                ? entry.spawnPoint.position
                : limbObject.transform.position;

            Quaternion spawnRot = entry.spawnPoint != null
                ? entry.spawnPoint.rotation
                : limbObject.transform.rotation;

            // disable the limb on the character
            limbObject.SetActive(false);

            //find and disable limb on the skeleton
            if (sectionTags.TryGetValue(entry.sectionId, out var tag))
            {
                tag.gameObject.SetActive(false);
            }

            // spawn the dropped piece
            if (entry.dropPrefab != null)
            {
                GameObject dropped = Instantiate(entry.dropPrefab, spawnPos, spawnRot);
            }
        }
    }
}