using System.Globalization;

namespace BlogPownas.Data;

public static class SiteDateFormatter
{
    private static readonly CultureInfo SwedishCulture = CultureInfo.GetCultureInfo("sv-SE");
    private static readonly CultureInfo EnglishCulture = CultureInfo.GetCultureInfo("en-US");

    public static string FormatSwedish(DateTimeOffset date) => date.ToString("d MMMM yyyy", SwedishCulture);

    public static string FormatEnglish(DateTimeOffset date) => date.ToString("MMM d, yyyy", EnglishCulture);
}
