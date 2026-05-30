using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Group24 Circuit Simulation Engine
/// 
/// Scope: series circuits with one battery, multiple resistance wires, multiple meters.
/// Computes total resistance, current, per-component voltage drop, and power dissipation.
/// Detects open circuits (insufficient wires) and short circuits (R ≈ 0).
/// 
/// PUBLIC API (other modules call these):
///   GetCurrent()                   → loop current in amperes
///   GetTotalResistance()           → equivalent series R in ohms
///   GetTotalVoltage()              → source EMF in volts
///   GetVoltageDrop(resistor)       → V across a specific ResistanceWire
///   GetPowerDissipated(resistor)   → P across a specific ResistanceWire
///   GetCircuitStatus()             → enum: Open / Closed / Short / NoSource
/// </summary>
public class CircuitSimulator : MonoBehaviour
{
    public enum CircuitStatus { NoSource, Open, Closed, Short, Overload }

    public static CircuitSimulator Instance { get; private set; }

    [Header("Settings")]
    [Range(1, 60)] public int updateRate = 20;
    public bool debugLog = false;

    [Tooltip("Each galvanometer adds this much resistance to the circuit (modelling coil)")]
    public float galvanometerCoilResistance = 0.5f;

    [Header("Runtime (read-only)")]
    [SerializeField] private CircuitStatus status = CircuitStatus.NoSource;
    [SerializeField] private float totalVoltage;
    [SerializeField] private float totalResistance;
    [SerializeField] private float circuitCurrent;
    [SerializeField] private int batteryCount;
    [SerializeField] private int resistorCount;
    [SerializeField] private int meterCount;
    [SerializeField] private int wireCount;

    private float updateTimer;

    public CircuitStatus GetCircuitStatus() => status;
    public float GetCurrent() => circuitCurrent;
    public float GetTotalVoltage() => totalVoltage;
    public float GetTotalResistance() => totalResistance;
    public bool IsClosed() => status == CircuitStatus.Closed || status == CircuitStatus.Overload;

    /// <summary>Voltage drop across a specific resistance wire (V = IR).</summary>
    public float GetVoltageDrop(ResistanceWire wire)
    {
        if (wire == null || !IsClosed()) return 0f;
        return circuitCurrent * wire.Resistance;
    }

    /// <summary>Power dissipated in a specific resistance wire (P = I²R).</summary>
    public float GetPowerDissipated(ResistanceWire wire)
    {
        if (wire == null || !IsClosed()) return 0f;
        return circuitCurrent * circuitCurrent * wire.Resistance;
    }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Update()
    {
        updateTimer += Time.deltaTime;
        if (updateTimer < 1f / updateRate) return;
        updateTimer = 0f;
        SolveCircuit();
    }

    void SolveCircuit()
    {
        // === 1. Census ===
        var batteries = Battery.AllInstances;
        var resistors = ResistanceWire.AllInstances;
        var meters = Galvanometer.AllInstances;

        batteryCount = batteries.Count;
        resistorCount = resistors.Count;
        meterCount = meters.Count;

        // Count drawn ConnectingWires in the scene (no WireManager dependency)
        wireCount = CountConnectingWires();

        // === 2. Need a battery to do anything ===
        if (batteryCount == 0)
        {
            status = CircuitStatus.NoSource;
            ApplyToMeters(0f);
            if (debugLog) Debug.Log("[Circuit] No battery in scene");
            return;
        }

        Battery source = batteries[0];
        totalVoltage = source.GetVoltage();

        // === 3. Closed-loop heuristic ===
        // For a series loop with N components, we need at least N wires to close it.
        // Components in the loop = battery + resistors + meters
        int componentsInLoop = 1 + resistorCount + meterCount;
        bool hasEnoughWires = wireCount >= componentsInLoop;
        bool hasLoad = resistorCount + meterCount >= 1;

        if (!hasLoad || !hasEnoughWires)
        {
            status = CircuitStatus.Open;
            circuitCurrent = 0f;
            totalResistance = 0f;
            ApplyToMeters(0f);
            if (debugLog) Debug.Log($"[Circuit] Open — wires:{wireCount} needed:{componentsInLoop}");
            return;
        }

        // === 4. Sum series resistance ===
        totalResistance = source.GetInternalResistance();
        foreach (var r in resistors) totalResistance += r.Resistance;
        totalResistance += meterCount * galvanometerCoilResistance;

        // === 5. Check for short circuit ===
        if (totalResistance < 0.001f)
        {
            status = CircuitStatus.Short;
            circuitCurrent = totalVoltage / 0.001f;  // huge current
            ApplyToMeters(circuitCurrent);
            if (debugLog) Debug.LogWarning("[Circuit] SHORT CIRCUIT");
            return;
        }

        // === 6. Ohm's Law ===
        circuitCurrent = totalVoltage / totalResistance;

        // Mark overload if any meter is at >1x its full scale
        bool anyOverload = false;
        foreach (var m in meters)
            if (Mathf.Abs(circuitCurrent) > 0.001f) anyOverload = anyOverload || (Mathf.Abs(circuitCurrent / 0.001f) > 1f);
        status = anyOverload ? CircuitStatus.Overload : CircuitStatus.Closed;

        // === 7. Push current to all meters ===
        ApplyToMeters(circuitCurrent);

        if (debugLog)
            Debug.Log($"[Circuit] V={totalVoltage:F2}V  R={totalResistance:F2}Ω  I={circuitCurrent * 1000f:F3}mA  status={status}");
    }

    void ApplyToMeters(float amps)
    {
        foreach (var m in Galvanometer.AllInstances)
            m.SetCurrent(amps);
    }

    int CountConnectingWires()
    {
        // ConnectingWire is the runtime-instantiated wire from WireManager
        // We count instances in the scene
        var wires = Object.FindObjectsByType<ConnectingWire>(FindObjectsSortMode.None);
        return wires != null ? wires.Length : 0;
    }
}