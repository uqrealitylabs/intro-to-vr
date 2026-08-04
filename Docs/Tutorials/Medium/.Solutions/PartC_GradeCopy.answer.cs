// VERIFIED Medium Part C answer (instructor).
// Must still expose letter, score, hit share, miss share.
// Locked by WorkshopSolutionTests.Medium_GradeSummaryKeepsLetterScoreAndShares.

// TODO: Template grade copy (Medium Part C)
public string FormatSummary()
{
    return $"GRADE {Letter}\n" +
           $"Score {Score}\n" +
           $"Hits {(HitShare * 100f):0.#}%   Miss {(MissShare * 100f):0.#}%";
}
