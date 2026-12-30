using System.Globalization;

namespace BlogPownas.Data;

[DataSource("Site", "./site.json")]
public sealed record SiteConfig(
    string Title,
    string Description,
    int CopyrightStartYear,
    string CopyrightText,
    string EnglishTitle,
    string EnglishDescription,
    string EnglishCopyrightText)
{
    public string Copyright => FormatCopyright(CopyrightText);

    public string EnglishCopyright => FormatCopyright(EnglishCopyrightText);

    private string FormatCopyright(string text) => string.Format(
        CultureInfo.InvariantCulture,
        "© {0}–{1} {2}",
        CopyrightStartYear,
        DateTime.Now.Year,
        text);
}
