using UnityEngine;

[CreateAssetMenu(fileName = "New Solution", menuName = "Group24/Solution Data")]
public class SolutionData : ScriptableObject
{
    [Header("Identification")]
    public string solutionName = "Unknown Solution";
    [TextArea(2, 4)]
    public string description;

    [Header("Electrical Properties")]
    [Tooltip("Electrical conductivity in Siemens/meter (S/m). Real values: distilled water ~5.5e-6, tap water ~0.05, salt water ~5.0")]
    public float conductivity = 0f;

    [Tooltip("Above this threshold, classified as a conductor")]
    public float conductorThreshold = 0.01f;

    [Header("Visual")]
    public Color liquidColor = new Color(0.7f, 0.85f, 1f, 0.7f);

    public bool IsConductor() => conductivity >= conductorThreshold;
    public string GetClassification()
    {
        if (conductivity >= conductorThreshold * 100f) return "Strong Conductor";
        if (conductivity >= conductorThreshold) return "Conductor";
        if (conductivity >= conductorThreshold * 0.01f) return "Weak Conductor";
        return "Insulator";
    }
}