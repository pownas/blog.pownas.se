using System.ComponentModel.DataAnnotations;
using BlogPownas.Settings;

namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class SettingsValidationTests
{
    [TestMethod]
    [DataRow(0, 9, 2, 20)]
    [DataRow(12, 2, 2, 20)]
    [DataRow(12, 9, -1, 20)]
    [DataRow(12, 9, 2, 0)]
    public void BlogSettingsRejectsInvalidNestedValues(
        int pageSize,
        int maximumVisiblePageNumbers,
        int mobilePageNumberRadius,
        int maxItems)
    {
        var settings = new BlogSettings
        {
            BlogBaseUrl = "https://blog.pownas.se",
            Pagination = new PaginationSettings
            {
                PageSize = pageSize,
                MaximumVisiblePageNumbers = maximumVisiblePageNumbers,
                MobilePageNumberRadius = mobilePageNumberRadius
            },
            RssFeed = new RssFeedSettings { MaxItems = maxItems }
        };

        Assert.Throws<ValidationException>(settings.Validate);
    }

    [TestMethod]
    public void BlogSettingsRequiresAnHttpOrHttpsBaseUrl()
    {
        var settings = new BlogSettings
        {
            BlogBaseUrl = "ftp://blog.pownas.se",
            Pagination = new PaginationSettings
            {
                PageSize = 12,
                MaximumVisiblePageNumbers = 9,
                MobilePageNumberRadius = 2
            },
            RssFeed = new RssFeedSettings { MaxItems = 20 }
        };

        Assert.Throws<ValidationException>(settings.Validate);
    }

    [TestMethod]
    public void GiscusCanBeDisabledWhenNeitherIdentifierIsConfigured()
    {
        var settings = new GiscusSettings();

        settings.Validate();

        Assert.IsFalse(settings.IsConfigured);
    }

    [TestMethod]
    public void GiscusRejectsInvalidBooleanOptionsWhenConfigured()
    {
        var settings = new GiscusSettings
        {
            Repository = "pownas/blog.pownas.se",
            RepositoryId = "repository-id",
            Category = "General",
            CategoryId = "category-id",
            Strict = "yes",
            ReactionsEnabled = "1",
            EmitMetadata = "0",
            InputPosition = "top",
            Theme = "preferred_color_scheme",
            Language = "en"
        };

        Assert.Throws<ValidationException>(settings.Validate);
    }
}
