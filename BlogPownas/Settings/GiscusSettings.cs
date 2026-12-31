using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace BlogPownas.Settings;

public sealed class GiscusSettings : IValidatableObject
{
    public const string SectionName = nameof(GiscusSettings);

    [RegularExpression(@"^[^/]+/[^/]+$")]
    public string Repository { get; set; } = string.Empty;

    public string RepositoryId { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string CategoryId { get; set; } = string.Empty;

    [RegularExpression("^[01]$")]
    public string Strict { get; set; } = string.Empty;

    [RegularExpression("^[01]$")]
    public string ReactionsEnabled { get; set; } = string.Empty;

    [RegularExpression("^[01]$")]
    public string EmitMetadata { get; set; } = string.Empty;

    [RegularExpression("^(top|bottom)$")]
    public string InputPosition { get; set; } = string.Empty;

    public string Theme { get; set; } = string.Empty;

    public string Language { get; set; } = string.Empty;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(RepositoryId) && !string.IsNullOrWhiteSpace(CategoryId);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(RepositoryId) && string.IsNullOrWhiteSpace(CategoryId))
            yield break;

        foreach (var (name, value) in new (string Name, string Value)[]
        {
            (nameof(Repository), Repository),
            (nameof(RepositoryId), RepositoryId),
            (nameof(Category), Category),
            (nameof(CategoryId), CategoryId),
            (nameof(Strict), Strict),
            (nameof(ReactionsEnabled), ReactionsEnabled),
            (nameof(EmitMetadata), EmitMetadata),
            (nameof(InputPosition), InputPosition),
            (nameof(Theme), Theme),
            (nameof(Language), Language)
        })
        {
            if (string.IsNullOrWhiteSpace(value))
                yield return new ValidationResult($"{name} is required when Giscus is configured.", [name]);
        }
    }
}
