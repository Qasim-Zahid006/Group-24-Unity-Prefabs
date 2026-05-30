using UnityEngine;
using TMPro;

public class Beaker : MonoBehaviour
{
    [Header("Sample")]
    [Tooltip("Drag a SolutionData asset here. Defines what's in the beaker.")]
    public SolutionData solution;

    [Header("References")]
    [SerializeField] private Renderer liquidRenderer;
    [SerializeField] private TMP_Text labelText;

    void Start() => ApplyVisuals();
    void OnValidate() => ApplyVisuals();

    public void ApplyVisuals()
    {
        if (solution == null) return;

        if (liquidRenderer != null)
        {
            Material instanceMat = Application.isPlaying
                ? liquidRenderer.material
                : liquidRenderer.sharedMaterial;
            instanceMat.color = solution.liquidColor;
        }

        if (labelText != null)
            labelText.text = solution.solutionName;
    }

    public SolutionData GetSolution() => solution;
}