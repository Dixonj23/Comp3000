using UnityEngine;

public class ResourceOrb : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] Renderer rend;
    [SerializeField] Color emptyColor = Color.gray;
    [SerializeField] Color filledColor = Color.cyan;
    [SerializeField] float glowIntensity = 2f;

    Material mat;
    float currentFill;

    void Awake()
    {
        if (!rend)
            rend = GetComponent<Renderer>();

        mat = rend.material;
    }

    void Update()
    {
        float bob = Mathf.Sin(Time.time * 2f) * 0.02f;
        transform.localPosition += Vector3.up * bob * Time.deltaTime;
    }

    public void SetFilled(float fill01, bool full)
    {
        currentFill = Mathf.Clamp01(fill01);

        // Scale fill (simple but effective)
        transform.localScale = Vector3.one * Mathf.Lerp(0.01f, 0.05f, currentFill);

        // Color lerp
        Color baseColor = Color.Lerp(emptyColor, filledColor, currentFill);
        mat.color = baseColor;

        // Emission when full
        if (full)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", filledColor * glowIntensity);
        }
        else
        {
            mat.SetColor("_EmissionColor", Color.black);
        }
    }
}
