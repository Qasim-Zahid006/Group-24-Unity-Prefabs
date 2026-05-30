# Group 24 — Electricity Module Package

**A reusable Unity prefab library for physics electricity experiments**

Group 24 · BS Artificial Intelligence · Information Technology University (ITU) Lahore · 2025 Batch

---

## Overview

This package provides **5 self-contained, drop-in Unity modules** for building electrical circuit experiments. Modules find each other automatically — drag prefabs into any scene, draw wires between their terminals, and the simulator engine solves Ohm's Law live.

Designed for the class-wide physics electricity simulator. Each module is documented, has a clean public API, and can be reused independently.

---

## Quick Start

1. **Import the package:** Double-click `Group24_Electricity.unitypackage` to import into your Unity project.
2. **Open the example scene:** `Assets/Modules/Group24_Electricity/Examples/Test_FullCircuit.unity`
3. **Press Play.** Wires are pre-drawn — galvanometer needle deflects from current flowing through the Nichrome resistance wire.
4. **Modify live:** Change Battery voltage, wire material, or length in the Inspector while playing — current updates in real time.

To use in your own scene:

1. Drag `WireManager` prefab into the scene (once per scene — it's a singleton)
2. Drag `Battery`, `ResistanceWire`, `Galvanometer` prefabs in
3. Create an empty GameObject named `_CircuitSimulator` and add the `CircuitSimulator` component
4. Hit Play. Click terminal-to-terminal to draw wires. Loop closes → current flows.

---

## Folder Structure

```
Assets/Modules/Group24_Electricity/
├── Prefabs/
│   ├── ResistanceWire.prefab
│   ├── ConnectingWire.prefab
│   ├── WireManager.prefab
│   ├── Galvanometer.prefab
│   ├── ConductivityTester.prefab
│   ├── Beaker.prefab
│   └── Battery.prefab
├── Scripts/
│   ├── ResistanceWire.cs
│   ├── ConnectingWire.cs
│   ├── WireManager.cs
│   ├── Galvanometer.cs
│   ├── ConductivityTester.cs
│   ├── Beaker.cs
│   ├── SolutionData.cs
│   ├── Battery.cs
│   └── CircuitSimulator.cs
├── Materials/
│   └── (wire materials, brass, dial face, bulb on/off, etc.)
├── Solutions/
│   ├── Solution_TapWater.asset
│   ├── Solution_SaltWater.asset
│   ├── Solution_DistilledWater.asset
│   └── Solution_Vinegar.asset
└── Examples/
    └── Test_FullCircuit.unity
```

---

## Modules

### Module 1 — ResistanceWire

A variable resistance wire that calculates resistance via the standard formula **R = ρL/A**.

**Prefab:** `Prefabs/ResistanceWire.prefab`

**Configurable in Inspector:**

| Field | Range | Description |
|---|---|---|
| `length` | 0.2 – 3 m | Wire length |
| `crossSectionArea` | 0.1 – 5 mm² | Cross-sectional area |
| `resistivity` | float | Auto-set by material preset, or override with Custom |
| `materialPreset` | enum | Copper / Constantan / Nichrome / Aluminum / Custom |

**Material preset resistivities** (Ω·mm²/m):
- Copper: 0.017
- Constantan: 0.49
- Nichrome: 1.10
- Aluminum: 0.028

**Public API:**

```csharp
public float Resistance              // computed live: R = ρL/A
public float CalculateVoltageDrop(float currentAmps)   // V = IR
public float CalculateCurrent(float voltage)           // I = V/R
public float CalculatePower(float currentAmps)         // P = I²R
public System.Action<float> OnResistanceChanged        // fires when R changes
public static IReadOnlyList<ResistanceWire> AllInstances   // scene-wide registry
```

**Terminals:** `terminalA_Anchor` and `terminalB_Anchor` — tagged `TerminalAnchor`.

---

### Module 2 — ConnectingWire + WireManager

Interactive curved wires drawn between any two `TerminalAnchor`-tagged objects.

**Prefabs:** `Prefabs/ConnectingWire.prefab`, `Prefabs/WireManager.prefab`

**How it works:**
1. WireManager listens for clicks in the scene
2. Click on any TerminalAnchor → starts a wire
3. Mouse follows cursor with snap preview
4. Click another TerminalAnchor → wire is created
5. Press **Escape** to cancel
6. Right-click an existing wire to delete it

**Features:**
- Bezier-curved geometry with natural sag
- Snap radius: 0.3 units
- Energized state changes wire color when current flows (driven by CircuitSimulator)

**Public API:**

```csharp
// WireManager (singleton)
public static WireManager Instance
public float snapRadius
public List<ConnectingWire> ActiveWires
```

---

### Module 3 — Galvanometer

A sensitive current-detection instrument with realistic damped-spring needle physics — overshoots and oscillates like a real moving-coil galvanometer.

**Prefab:** `Prefabs/Galvanometer.prefab`

**Specifications:**
- Full-scale current: 1 mA (configurable)
- Detection threshold: 5 μA (noise floor)
- Max needle deflection: ±60°
- Damping ratio: 0.35 (underdamped, gives visible overshoot)
- Spring stiffness: 80

**Configurable in Inspector:**

| Field | Default | Description |
|---|---|---|
| `fullScaleAmps` | 0.001 | Current at maximum deflection |
| `detectionThreshold` | 5e-6 | Below this, treated as zero |
| `maxDeflection` | 60° | Max needle angle |
| `stiffness` | 80 | Spring constant |
| `damping` | 0.35 | Damping ratio |

**Public API:**

```csharp
public void SetCurrent(float amps)              // primary input — Module 5 calls this
public float GetCurrentAmps()                   // current value in amps
public float GetCurrentMilliAmps()              // same, in mA
public bool IsDetectingCurrent()                // above noise floor?
public bool IsOverloaded()                      // beyond full-scale?
public static IReadOnlyList<Galvanometer> AllInstances
```

**Visual feedback:**
- Needle deflects with realistic oscillation
- Readout text updates live in mA
- Text turns red on overload

**Terminals:** `TerminalLeft`, `TerminalRight` — tagged `TerminalAnchor`.

---

### Module 4 — Conductivity Tester + Beaker

Tests whether liquid solutions conduct electricity. **Data-driven** — other groups can define new solutions without writing code by creating SolutionData ScriptableObject assets.

**Prefabs:** `Prefabs/ConductivityTester.prefab`, `Prefabs/Beaker.prefab`

**Workflow:**
1. Drop the ConductivityTester prefab into your scene
2. Drop a Beaker prefab in
3. Assign a SolutionData asset to the Beaker's `Solution` field
4. Move the Beaker into the sample slot below the probes
5. Bulb lights if the solution is a conductor

**Included SolutionData assets:**

| Solution | Conductivity (S/m) | Classification |
|---|---|---|
| Salt Water | 5.0 | Strong Conductor |
| Vinegar (5%) | 0.5 | Conductor |
| Tap Water | 0.05 | Conductor (weak) |
| Distilled Water | 5.5e-6 | Insulator |

**Creating a custom solution (no code):**

1. Project window → right-click → Create → **Group24** → **Solution Data**
2. Name it (e.g. `Solution_SugarWater`)
3. Fill in conductivity, threshold, liquid color, description
4. Drag the asset into any Beaker's `Solution` slot — done

**Public API:**

```csharp
// ConductivityTester
public bool IsConducting()
public Beaker GetCurrentSample()
public SolutionData GetCurrentSolution()
public void TestSample(Beaker beaker)
public void ResetTester()

// Beaker
public SolutionData solution               // drag any SolutionData here
public SolutionData GetSolution()

// SolutionData (ScriptableObject)
public string solutionName
public float conductivity
public float conductorThreshold
public Color liquidColor
public bool IsConductor()
public string GetClassification()           // "Strong Conductor" / "Conductor" / "Weak Conductor" / "Insulator"
```

---

### Module 5 — Circuit Simulator

The brain. A scene-wide singleton that auto-discovers all batteries, resistance wires, and galvanometers, solves Ohm's Law for the series loop, and pushes current values to all connected meters.

**Component:** `CircuitSimulator.cs` (attach to an empty GameObject, typically named `_CircuitSimulator`)

**How it works:**

```
Every frame (configurable rate, default 20 Hz):
  1. Census all batteries, resistors, meters, wires in scene
  2. Check loop closure (enough wires drawn?)
  3. Sum series resistance:  R_total = R_internal + ΣR_wires + ΣR_coils
  4. Apply Ohm's Law:        I = V / R_total
  5. Push I to all galvanometers
  6. Determine status: NoSource / Open / Closed / Short / Overload
```

**Configurable in Inspector:**

| Field | Default | Description |
|---|---|---|
| `updateRate` | 20 Hz | Solver tick rate |
| `galvanometerCoilResistance` | 0.5 Ω | Coil resistance per meter (added to total R) |
| `debugLog` | false | Print V, R, I to Console each solve |

**Public API:**

```csharp
public static CircuitSimulator Instance

public CircuitStatus GetCircuitStatus()                // enum: NoSource / Open / Closed / Short / Overload
public bool IsClosed()                                 // true if Closed or Overload
public float GetCurrent()                              // loop current in amps
public float GetTotalVoltage()                         // source EMF
public float GetTotalResistance()                      // equivalent series R
public float GetVoltageDrop(ResistanceWire wire)       // V = IR for this wire
public float GetPowerDissipated(ResistanceWire wire)   // P = I²R for this wire
```

**Circuit Status enum:**

| Status | Meaning |
|---|---|
| `NoSource` | No Battery in scene |
| `Open` | Insufficient wires to close the loop |
| `Closed` | Valid loop, current flowing normally |
| `Short` | Total resistance ≈ 0 (dangerous) |
| `Overload` | Current exceeds galvanometer full-scale |

---

### Battery (support module for M5)

Voltage source for the circuit.

**Prefab:** `Prefabs/Battery.prefab`

**Configurable:**

| Field | Default | Description |
|---|---|---|
| `voltage` | 1.5 V | EMF |
| `internalResistance` | 0.1 Ω | Real-world battery internal R |

**Public API:**

```csharp
public float voltage
public float GetVoltage()
public float GetInternalResistance()
public Transform GetPositiveTerminal()
public Transform GetNegativeTerminal()
public static IReadOnlyList<Battery> AllInstances
```

**Terminals:** `PositiveCap`, `NegativeCap` — both tagged `TerminalAnchor`.

---

## How Modules Find Each Other

The architecture uses an **auto-registry pattern**. Every electrical module's MonoBehaviour adds itself to a static list in `OnEnable` and removes itself in `OnDisable`:

```csharp
// Pattern used in Battery, ResistanceWire, Galvanometer
private static readonly List<TYPE> allInstances = new();
public static IReadOnlyList<TYPE> AllInstances => allInstances;
void OnEnable()  => allInstances.Add(this);
void OnDisable() => allInstances.Remove(this);
```

`CircuitSimulator` iterates these registries every solve cycle. No `FindObjectsByType` calls per frame, no Singleton scene wiring required — just drop prefabs in and they're discovered.

---

## Integration Examples

### Example 1 — Read the live current from any galvanometer

```csharp
Galvanometer myMeter = FindAnyObjectByType<Galvanometer>();
float mA = myMeter.GetCurrentMilliAmps();
Debug.Log($"Current reading: {mA:F2} mA");
```

### Example 2 — Calculate power dissipated in a heating wire

```csharp
ResistanceWire heater = GetComponent<ResistanceWire>();
float power = CircuitSimulator.Instance.GetPowerDissipated(heater);
Debug.Log($"Heater dissipating {power * 1000f:F1} mW");
```

### Example 3 — Test for a closed circuit before running experiment logic

```csharp
if (CircuitSimulator.Instance.IsClosed())
{
    StartExperiment();
}
else
{
    UIWarning.Show("Complete the circuit first!");
}
```

### Example 4 — Custom voltmeter using engine APIs

```csharp
public class Voltmeter : MonoBehaviour
{
    public ResistanceWire targetWire;
    public TMP_Text display;

    void Update()
    {
        if (CircuitSimulator.Instance == null) return;
        float v = CircuitSimulator.Instance.GetVoltageDrop(targetWire);
        display.text = $"{v:F3} V";
    }
}
```

### Example 5 — Reacting to circuit changes (event-driven)

```csharp
ResistanceWire wire = GetComponent<ResistanceWire>();
wire.OnResistanceChanged += (newR) =>
{
    Debug.Log($"Wire resistance just changed to {newR:F3} Ω");
};
```

### Example 6 — Adding a new solution for the Conductivity Tester (no code)

1. Project window → right-click → Create → **Group24** → **Solution Data**
2. Fill in:
   - Solution Name: `Lemon Juice`
   - Conductivity: `0.3`
   - Conductor Threshold: `0.01`
   - Liquid Color: yellow with alpha 200
3. Drag the asset into any Beaker's `Solution` slot — bulb behavior is automatic.

---

## Tags Used

This package uses a single Unity tag:

- **`TerminalAnchor`** — applied to every electrical terminal (battery caps, wire ends, galvanometer terminals). The `WireManager` uses this tag to detect snap targets.

Make sure this tag exists in your project's **Tags & Layers** settings. If you import the .unitypackage into a fresh project, you may need to add this tag once.

---

## Known Limitations

We're being upfront — this is an introductory physics simulator, not a SPICE replacement.

| Supported | Not Supported |
|---|---|
| Series circuits with 1 battery | Parallel branches (mesh analysis) |
| Resistors, galvanometers | Capacitors, inductors |
| Variable resistance (live editing) | AC sources |
| Open / closed / short detection | Transient analysis |
| Power dissipation per resistor | Time-domain simulation |
| Custom solutions for conductivity | Semiconductor components |

**Multiple batteries:** Only the first registered Battery is used as the active source. Additional batteries are ignored.

**Topology validation:** The simulator's "loop closed" check is heuristic — it requires at least `1 + resistorCount + meterCount` ConnectingWires in the scene. It does not perform graph-traversal verification of actual terminal connections. For our scope (series circuits), this is reliable.

---

## Troubleshooting

**Galvanometer needle doesn't move when circuit is closed:**
- Confirm `_CircuitSimulator` exists in the scene with the `CircuitSimulator` script attached
- Check Console for `[Circuit] Open — wires:X needed:Y` — you need at least Y wires
- Verify Battery's voltage is non-zero

**"Open circuit" status even though all wires are drawn:**
- Each component (battery + every resistor + every meter) needs an incoming AND outgoing wire
- For 1 battery + 1 resistor + 1 meter you need exactly 3 wires
- For 1 battery + 2 resistors + 1 meter you need 4 wires

**Wire won't snap to terminal:**
- Verify the terminal GameObject is tagged `TerminalAnchor`
- Confirm the terminal has a Collider component
- WireManager snap radius is 0.3 units — terminals further apart won't snap

**Conductivity Tester doesn't react to Beaker:**
- Beaker needs a `Collider` and `Rigidbody` (kinematic)
- ConductivityTester's `SampleSlot` needs a Collider with **Is Trigger** checked
- Beaker's `Solution` field must reference a SolutionData asset

**Compile errors after import:**
- Ensure TextMeshPro is imported (Window → TextMeshPro → Import TMP Essential Resources)
- Verify `TerminalAnchor` tag exists in Project Settings

---

## Module Compatibility Matrix

Which modules can drive which? Useful when other groups are integrating.

| | Galvanometer | ResistanceWire | Conductivity Tester | Custom Module |
|---|---|---|---|---|
| **Battery** | via Simulator | via Simulator | — | via Simulator |
| **ResistanceWire** | via Simulator | series-summed | — | wire.Resistance |
| **Galvanometer** | — | — | — | g.GetCurrentAmps() |
| **Simulator** | direct SetCurrent | reads R | — | full API |
| **Beaker → CT** | — | — | trigger volume | — |

---

## Credits

**Group 24** — Module Library Submission

Course: Module Library Project  
Program: BS Artificial Intelligence  
Institution: Information Technology University (ITU) Lahore  
Batch: 2025

---

## License

Internal academic use — Group 24, ITU Lahore. Other groups in the class-wide physics simulator project are granted full usage rights to integrate these modules.

---

## Changelog

**v1.0** (initial release)
- 5 modules complete: ResistanceWire, ConnectingWire/WireManager, Galvanometer, Conductivity Tester, Circuit Simulator
- Battery support module
- 4 example solutions (Salt Water, Tap Water, Distilled Water, Vinegar)
- Full test scene included
- Public API documented

