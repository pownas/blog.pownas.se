using Bevel.Markdown;

namespace BlogPownas.Data;

[DataSource("Posts", "./**/*.md", OrderBy = "Date desc, Title")]
public sealed record BlogPost(
    [Unique(IgnoreCase = true)] string Slug,
    string Title,
    DateTimeOffset Date,
    string Category,
    [Reference("Authors")] Author Author,
    string RawMarkdown,
    string[] Tags = null!,
    string Summary = "",
    [Process<ExcerptProcessor>(nameof(RawMarkdown))]
    string Excerpt = "")
{
    public string Year => Date.ToString("yyyy", System.Globalization.CultureInfo.InvariantCulture);
    public string Month => Date.ToString("MM", System.Globalization.CultureInfo.InvariantCulture);
    public string Day => Date.ToString("dd", System.Globalization.CultureInfo.InvariantCulture);
}
