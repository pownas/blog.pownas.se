using System.ComponentModel.DataAnnotations;

namespace BlogPownas.Settings;

public sealed class GiscusSettings
{
    public const string SectionName = nameof(GiscusSettings);

    [Required]
    [RegularExpression(@"^[^/]+/[^/]+$")]
    public string Repository { get; set; } = string.Empty;

    [Required]
    public string RepositoryId { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = string.Empty;

    [Required]
    public string CategoryId { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^[01]$")]
    public string Strict { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^[01]$")]
    public string ReactionsEnabled { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^[01]$")]
    public string EmitMetadata { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(top|bottom)$", MatchTimeoutInMilliseconds = 1000)]
    public string InputPosition { get; set; } = string.Empty;

    [Required]
    public string Theme { get; set; } = string.Empty;

    [Required]
    public string Language { get; set; } = string.Empty;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(RepositoryId) && !string.IsNullOrWhiteSpace(CategoryId);

    public void Validate()
    {
        if (!IsConfigured && string.IsNullOrWhiteSpace(RepositoryId) && string.IsNullOrWhiteSpace(CategoryId))
            return;

        SettingsValidation.Validate(this);
    }
}
