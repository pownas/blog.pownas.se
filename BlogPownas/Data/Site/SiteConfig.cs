using System.Globalization;

namespace BlogPownas.Data;

[DataSource("Site", "./site.json")]
public sealed record SiteConfig(
    string Title,
    string Description,
    int CopyrightStartYear,
    string CopyrightText)
{
    public string Copyright => string.Format(
        CultureInfo.InvariantCulture,
        "© {0}–{1} {2}",
        CopyrightStartYear,
        DateTime.Now.Year,
        CopyrightText);
}
