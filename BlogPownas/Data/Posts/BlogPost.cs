using Bevel.Markdown;
using System.Globalization;

namespace BlogPownas.Data;

[DataSource("Posts", "./**/*.md", OrderBy = "Date desc, Title")]
public sealed record BlogPost(
    [Unique(IgnoreCase = true)] string Slug,
    string Title,
    DateTimeOffset Date,
    string RawMarkdown,
    [GroupBy("Tags")] string[] Tags = null!,
    string Summary = "",
    [Process<ExcerptProcessor>(nameof(RawMarkdown))]
    string Excerpt = "")
{
    public string Author => "Pownas";

    public string Year => Date.ToString("yyyy", CultureInfo.InvariantCulture);
    public string Month => Date.ToString("MM", CultureInfo.InvariantCulture);
    public string Day => Date.ToString("dd", CultureInfo.InvariantCulture);

    public string UrlSlug
    {
        get
        {
            var filenamePrefix = Date.ToString("yyyy-MM-dd-", CultureInfo.InvariantCulture);
            if (!Slug.StartsWith(filenamePrefix, StringComparison.Ordinal))
                throw new InvalidOperationException($"Post filename slug '{Slug}' must start with '{filenamePrefix}'.");

            return Slug[filenamePrefix.Length..];
        }
    }
}
