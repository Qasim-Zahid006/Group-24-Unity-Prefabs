using UnityEngine;
using TMPro;

public class ConductivityTester : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Renderer bulbRenderer;
    [SerializeField] private TMP_Text statusLabel;
    [SerializeField] private Collider sampleSlot;

    [Header("Materials")]
    [SerializeField] private Material bulbOffMaterial;
    [SerializeField] private Material bulbOnMaterial;

    [Header("Display Colors")]
    [SerializeField] private Color insulatorColor = Color.gray;
    [SerializeField] private Color conductorColor = new Color(0.2f, 0.9f, 0.3f);
    [SerializeField] private Color emptyColor = new Color(0.7f, 0.7f, 0.7f);

    [Header("Runtime (read-only)")]
    [SerializeField] private Beaker currentSample;
    [SerializeField] private bool isConducting;

    public bool IsConducting() => isConducting;
    public Beaker GetCurrentSample() => currentSample;
    public SolutionData GetCurrentSolution() => currentSample != null ? currentSample.GetSolution() : null;

    void Start()
    {
        ResetTester();
    }

    void OnTriggerEnter(Collider other)
    {
        Beaker beaker = other.GetComponentInParent<Beaker>();
        if (beaker != null) TestSample(beaker);
    }

    void OnTriggerExit(Collider other)
    {
        Beaker beaker = other.GetComponentInParent<Beaker>();
        if (beaker != null && beaker == currentSample) ResetTester();
    }

    public void TestSample(Beaker beaker)
    {
        currentSample = beaker;
        SolutionData solution = beaker.GetSolution();

        if (solution == null)
        {
            UpdateDisplay(false, "No solution", emptyColor);
            return;
        }

        isConducting = solution.IsConductor();
        string classification = solution.GetClassification();
        Color color = isConducting ? conductorColor : insulatorColor;
        UpdateDisplay(isConducting, $"{solution.solutionName}\n{classification}", color);
    }

    public void ResetTester()
    {
        currentSample = null;
        isConducting = false;
        UpdateDisplay(false, "Place sample", emptyColor);
    }

    void UpdateDisplay(bool conducting, string status, Color textColor)
    {
        if (bulbRenderer != null)
            bulbRenderer.material = conducting ? bulbOnMaterial : bulbOffMaterial;

        if (statusLabel != null)
        {
            statusLabel.text = status;
            statusLabel.color = textColor;
        }
    }
}