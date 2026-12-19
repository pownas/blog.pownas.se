namespace BlogPownas.Data;

[DataSource("Authors", "./authors.json")]
public sealed record Author(
    [Unique(IgnoreCase = true)] string Id,
    string Name,
    string Bio);
