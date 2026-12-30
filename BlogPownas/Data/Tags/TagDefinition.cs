namespace BlogPownas.Data;

[DataSource("TagDefinitions", "./tags.json", OrderBy = "Title")]
public sealed record TagDefinition(
    [Unique(IgnoreCase = true)] string Name,
    string Title,
    string Description,
    [Unique(IgnoreCase = true)] string EnglishSlug,
    string EnglishTitle,
    string EnglishDescription);
