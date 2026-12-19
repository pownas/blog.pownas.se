namespace BlogPownas.Data;

[DataSource("Site", "./site.yaml")]
public sealed record SiteConfig(
    string Title,
    string Description,
    string Copyright);
