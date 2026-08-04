// VERIFIED Hard Part C answer (instructor).
// Workshop template returns empty. Done returns STREAK BROKEN after a broken streak.

// TODO: Template miss banner (Hard Part C)
public static string MissBannerTag(int multiplierValue, int misses)
{
    return multiplierValue <= 0 && misses > 0 ? "\nSTREAK BROKEN" : string.Empty;
}
