namespace BlogPownas.Data;

[DataSource("Categories", "./**/*.md", OrderBy = "Title")]
public sealed record BlogCategory(
    [Unique(IgnoreCase = true)] string Slug,
    string Title,
    string CategoryName,
    string Description);
