// VERIFIED Hard Part C answer (instructor).
// Locked by WorkshopSolutionTests.Hard_MissBannerAppearsOnlyAfterBrokenStreak.

// TODO: student miss banner (Hard Part C)
string missTag = HitCounter.MissBannerTag(multiplier, missCount);
// which is the same as:
// string missTag = multiplier <= 0 && missCount > 0 ? "\nSTREAK BROKEN" : string.Empty;
