# Hard solutions (instructor)

## Part A

```csharp
// TODO: student starting lives (Hard Part A)
public const int DefaultLives = 5;
```

`GameSession.FinishTurn(died: true)` should surface `KO` plus `GradeReport.FormatSummary()`.

## Part B

Thresholds are taste. Example softer ladder:

```csharp
// TODO: student grade thresholds (Hard Part B)
string letter =
    accuracy >= 0.96f ? "SSS" :
    accuracy >= 0.90f ? "SS" :
    accuracy >= 0.82f ? "S" :
    accuracy >= 0.70f ? "A" :
    accuracy >= 0.55f ? "B" :
    accuracy >= 0.40f ? "C" :
    accuracy >= 0.25f ? "D" : "E";
```

Update tests to match. Never leave thresholds and tests disagreeing.

## Part C

```csharp
// TODO: student miss banner (Hard Part C)
string missTag = multiplier <= 0 && missCount > 0 ? "\nSTREAK BROKEN" : string.Empty;
m_ComboText.text = $"{title}\n{combo}  ×{multiplier}\nPATTERN {step}/{len}{missTag}";
```
