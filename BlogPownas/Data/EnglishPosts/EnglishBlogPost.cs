using Bevel.Markdown;
using System.Globalization;

namespace BlogPownas.Data;

[DataSource("EnglishPosts", "./**/*.md", OrderBy = "Date desc, Title")]
public sealed record EnglishBlogPost(
    [Unique(IgnoreCase = true)] string Slug,
    [Unique(IgnoreCase = true)] string TranslationId,
    string Title,
    DateTimeOffset Date,
    string RawMarkdown,
    string[] Tags = null!,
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
