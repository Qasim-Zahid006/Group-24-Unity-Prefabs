using UnityEngine;

/// <summary>
/// ResistanceWire Module
/// 
/// A reusable resistance wire for circuit-based experiments.
/// Calculates resistance using R = ρL/A.
/// Material preset auto-updates resistivity AND wire's visual material.
/// 
/// USAGE BY OTHER MODULES:
///   - wire.Resistance              → current R in ohms
///   - wire.CalculateVoltageDrop(I) → V = IR
///   - wire.CalculateCurrent(V)     → I = V/R
///   - wire.CalculatePower(I)       → P = I²R
/// </summary>
public class ResistanceWire : MonoBehaviour
{
    [Header("Wire Physical Properties")]
    [Range(0.2f, 3f)] public float length = 1f;
    [Range(0.1f, 5f)] public float crossSectionArea = 1f;
    [Tooltip("Auto-set by Material Preset, or override with Custom")]
    public float resistivity = 0.49f;

    [Header("Material Preset")]
    [Tooltip("Choose wire material - auto-updates resistivity AND wire color")]
    public WireMaterial materialPreset = WireMaterial.Constantan;

    public enum WireMaterial
    {
        Copper, Constantan, Nichrome, Aluminum, Custom
    }

    [Header("Visual References")]
    public Transform wireBody;
    public Transform terminalLeft;
    public Transform terminalRight;

    [Header("Connection Anchors (for other modules)")]
    public Transform terminalA_Anchor;
    public Transform terminalB_Anchor;

    [Header("Wire Visual Materials (drag from Materials folder)")]
    [Tooltip("Material applied when preset is Copper")]
    public Material matCopper;
    [Tooltip("Material applied when preset is Constantan")]
    public Material matConstantan;
    [Tooltip("Material applied when preset is Nichrome")]
    public Material matNichrome;
    [Tooltip("Material applied when preset is Aluminum")]
    public Material matAluminum;
    [Tooltip("Material applied when preset is Custom (or fallback)")]
    public Material matCustom;
    private static readonly System.Collections.Generic.List<ResistanceWire> allInstances = new();
    public static System.Collections.Generic.IReadOnlyList<ResistanceWire> AllInstances => allInstances;
    void OnEnable() => allInstances.Add(this);
    void OnDisable() => allInstances.Remove(this);
    public System.Action<float> OnResistanceChanged;

    public float Resistance
    {
        get { return resistivity * length / crossSectionArea; }
    }

    private float lastResistance;
    private WireMaterial lastPreset;

    void Start()
    {
        ApplyMaterialPreset();
        UpdateVisuals();
        lastResistance = Resistance;
        lastPreset = materialPreset;
        Debug.Log($"ResistanceWire ready: R = {Resistance:F3} Ω ({materialPreset})");
    }

    void Update()
    {
        if (materialPreset != lastPreset)
        {
            ApplyMaterialPreset();
            lastPreset = materialPreset;
        }

        if (!Mathf.Approximately(Resistance, lastResistance))
        {
            UpdateVisuals();
            OnResistanceChanged?.Invoke(Resistance);
            lastResistance = Resistance;
        }
    }

    void ApplyMaterialPreset()
    {
        // Update resistivity
        switch (materialPreset)
        {
            case WireMaterial.Copper: resistivity = 0.017f; break;
            case WireMaterial.Constantan: resistivity = 0.49f; break;
            case WireMaterial.Nichrome: resistivity = 1.10f; break;
            case WireMaterial.Aluminum: resistivity = 0.028f; break;
                // Custom = keep current value
        }

        // Update wire's visual material
        ApplyWireMaterial();
    }

    void ApplyWireMaterial()
    {
        if (wireBody == null) return;

        Renderer rend = wireBody.GetComponent<Renderer>();
        if (rend == null) return;

        Material chosen = null;
        switch (materialPreset)
        {
            case WireMaterial.Copper: chosen = matCopper; break;
            case WireMaterial.Constantan: chosen = matConstantan; break;
            case WireMaterial.Nichrome: chosen = matNichrome; break;
            case WireMaterial.Aluminum: chosen = matAluminum; break;
            case WireMaterial.Custom: chosen = matCustom; break;
        }

        if (chosen != null)
        {
            rend.sharedMaterial = chosen;  // sharedMaterial avoids creating new instances
        }
    }

    void UpdateVisuals()
    {
        // Stretch wire body length
        if (wireBody != null)
        {
            Vector3 s = wireBody.localScale;
            s.y = length / 2f;
            wireBody.localScale = s;
        }

        // Terminals at wire ends (length/2 because cylinder default height is 2)
        if (terminalLeft != null)
        {
            Vector3 p = terminalLeft.localPosition;
            terminalLeft.localPosition = new Vector3(-length / 2f, p.y, p.z);
        }
        if (terminalRight != null)
        {
            Vector3 p = terminalRight.localPosition;
            terminalRight.localPosition = new Vector3(length / 2f, p.y, p.z);
        }
    }

    // ===== OHM'S LAW PUBLIC API =====

    public float CalculateVoltageDrop(float currentAmps) => currentAmps * Resistance;

    public float CalculateCurrent(float voltage)
    {
        if (Resistance <= 0.0001f) return 0;
        return voltage / Resistance;
    }

    public float CalculatePower(float currentAmps) => currentAmps * currentAmps * Resistance;

    // ===== EDITOR HELPERS =====

    void OnValidate()
    {
        if (Application.isPlaying)
        {
            ApplyMaterialPreset();
            UpdateVisuals();
        }
    }

    void OnDrawGizmosSelected()
    {
#if UNITY_EDITOR
        UnityEditor.Handles.Label(
            transform.position + Vector3.up * 0.3f,
            $"R = {Resistance:F2} Ω\nL = {length}m  A = {crossSectionArea}mm²\n{materialPreset}"
        );
#endif
    }
}