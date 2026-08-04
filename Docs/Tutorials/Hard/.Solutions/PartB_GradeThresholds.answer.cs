// VERIFIED Hard Part B answer (instructor).
// This is the SHIPPED ladder. Do not invent a softer ladder without updating tests.
// Locked by WorkshopSolutionTests.Hard_ShippedGradeThresholdsMatchSolutionsReadme.

// TODO: Template grade thresholds (Hard Part B)
string letter =
    accuracy >= 0.98f ? "SSS" :
    accuracy >= 0.94f ? "SS" :
    accuracy >= 0.88f ? "S" :
    accuracy >= 0.78f ? "A" :
    accuracy >= 0.65f ? "B" :
    accuracy >= 0.50f ? "C" :
    accuracy >= 0.35f ? "D" : "E";
