using System.ComponentModel.DataAnnotations;

namespace BlogPownas.Settings;

public sealed class BlogSettings
{
    public const string SectionName = nameof(BlogSettings);

    [Required]
    [Url]
    public string BlogBaseUrl { get; set; } = string.Empty;

    [Required]
    public PaginationSettings Pagination { get; set; } = new();

    [Required]
    public RssFeedSettings RssFeed { get; set; } = new();

    public void Validate()
    {
        SettingsValidation.Validate(this);

        if (!Uri.TryCreate(BlogBaseUrl, UriKind.Absolute, out var blogBaseUri)
            || blogBaseUri.Scheme is not ("http" or "https")
            || string.IsNullOrWhiteSpace(blogBaseUri.Host))
        {
            throw new ValidationException("BlogBaseUrl must be an absolute HTTP or HTTPS URL.");
        }

        Pagination.Validate();
        RssFeed.Validate();
    }
}
