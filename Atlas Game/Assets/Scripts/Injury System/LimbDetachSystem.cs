using System.Collections.Generic;
using UnityEngine;

public class LimbDropSystem : MonoBehaviour
{
    [System.Serializable]
    public class LimbDropEntry
    {
        [Header("Section")]
        public string sectionId;

        [Header("Attached Character Pieces")]
        public SkinnedMeshRenderer[] attachedMeshes;   // all live meshes for this section
        public GameObject sectionObject;               // collider/tag object to disable

        [Header("Dropped Pieces")]
        public GameObject[] dropPrefabs;               //multiple prefabs per section
        public Transform spawnPoint;                   

        [Header("Hierarchy")]
        public List<string> childSections = new();     // remove these too if this section is removed
    }

    [Header("References")]
    [SerializeField] BodyHealth bodyHealth;
    [SerializeField] List<LimbDropEntry> entries = new();

    [Header("Drop Physics")]
    [SerializeField] float forwardImpulse = 1.5f;
    [SerializeField] float upwardImpulse = 1.25f;
    [SerializeField] float torqueImpulse = 2f;

    readonly Dictionary<string, LimbDropEntry> lookup = new();
    readonly HashSet<string> removedSections = new();

    void Awake()
    {
        if (bodyHealth == null)
            bodyHealth = GetComponent<BodyHealth>();

        lookup.Clear();

        foreach (var entry in entries)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.sectionId))
                continue;

            if (!lookup.ContainsKey(entry.sectionId))
                lookup.Add(entry.sectionId, entry);
            else
                Debug.LogWarning($"LimbDropSystem: Duplicate section id '{entry.sectionId}' on {name}");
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
        {
            Debug.LogWarning($"LimbDropSystem: No entry found for section '{sectionId}' on {name}");
            return;
        }

        removedSections.Add(sectionId);

        DropEntry(entry);

        foreach (string childSection in entry.childSections)
        {
            RemoveSectionRecursive(childSection);
        }
    }

    void DropEntry(LimbDropEntry entry)
    {
        Vector3 spawnPos = transform.position;
        Quaternion spawnRot = transform.rotation;

        if (entry.spawnPoint != null)
        {
            spawnPos = entry.spawnPoint.position;
            spawnRot = entry.spawnPoint.rotation;
        }
        else if (entry.attachedMeshes != null && entry.attachedMeshes.Length > 0 && entry.attachedMeshes[0] != null)
        {
            spawnPos = entry.attachedMeshes[0].transform.position;
            spawnRot = entry.attachedMeshes[0].transform.rotation;
        }

        // Disable all live meshes for this section
        if (entry.attachedMeshes != null)
        {
            foreach (var mesh in entry.attachedMeshes)
            {
                if (mesh != null)
                    mesh.gameObject.SetActive(false);
            }
        }

        // Disable the collider/tag object for this section
        if (entry.sectionObject != null)
        {
            foreach (var col in entry.sectionObject.GetComponentsInChildren<Collider>(true))
            {
                col.enabled = false;
            }

            entry.sectionObject.SetActive(false);
        }

        // Spawn all dropped prefabs for this section
        if (entry.dropPrefabs != null)
        {
            foreach (var prefab in entry.dropPrefabs)
            {
                if (prefab == null)
                    continue;

                GameObject dropped = Instantiate(prefab, spawnPos, spawnRot);

                if (dropped.TryGetComponent<Rigidbody>(out var rb))
                {
                    Vector3 impulse =
                        transform.forward * forwardImpulse +
                        Vector3.up * upwardImpulse;

                    rb.AddForce(impulse, ForceMode.Impulse);
                    rb.AddTorque(Random.insideUnitSphere * torqueImpulse, ForceMode.Impulse);
                }
            }
        }
    }

    public void RemoveSection(string sectionId)
    {
        RemoveSectionRecursive(sectionId);
    }

    public void RemoveSections(params string[] sectionIds)
    {
        foreach (string id in sectionIds)
        {
            RemoveSectionRecursive(id);
        }
    }

}