using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;

namespace BlogPownas.Settings;

public sealed class BlogSettings : IValidatableObject
{
    public const string SectionName = nameof(BlogSettings);

    [Required]
    [Url]
    public string BlogBaseUrl { get; set; } = string.Empty;

    [Required]
    public PaginationSettings Pagination { get; set; } = new();

    [Required]
    public RssFeedSettings RssFeed { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Uri.TryCreate(BlogBaseUrl, UriKind.Absolute, out var blogBaseUri)
            || blogBaseUri.Scheme is not ("http" or "https")
            || string.IsNullOrWhiteSpace(blogBaseUri.Host))
        {
            yield return new ValidationResult(
                "BlogBaseUrl must be an absolute HTTP or HTTPS URL.",
                [nameof(BlogBaseUrl)]);
        }

        foreach (var result in ValidateNested(Pagination, nameof(Pagination)))
            yield return result;

        foreach (var result in ValidateNested(RssFeed, nameof(RssFeed)))
            yield return result;
    }

    private static IEnumerable<ValidationResult> ValidateNested(object settings, string propertyName)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(settings, new ValidationContext(settings), results, validateAllProperties: true);

        return results.Select(result => new ValidationResult(
            $"{propertyName}: {result.ErrorMessage}",
            result.MemberNames.Select(memberName => $"{propertyName}.{memberName}")));
    }
}
