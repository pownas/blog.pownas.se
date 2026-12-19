using Bevel.Markdown;
using Markdig;

namespace BlogPownas.Data;

public static class SiteMarkdown
{
    // Markdown is rendered in two places, and each has its own service container:
    //   * Build time: processors such as ReadingMinutesProcessor and ExcerptProcessor run while Bevel loads Data/**,
    //     using the services registered in DataStartup.
    //   * Render time: <MarkdownContent> turns Markdown into HTML inside your pages, using Program.cs services.
    // Calling this one method from both places keeps the two pipelines identical. It is just a convention: you own
    // DataStartup, so register different things at build time if you need to.
    public static IServiceCollection AddSiteMarkdown(this IServiceCollection services)
        => services.AddBevelMarkdown(options =>
        {
            options.WordsPerMinute = 220;
            options.UseDefaults = false;
            options.Pipeline(builder => builder
                .UseAdvancedExtensions()
                .UseGenericAttributes()
                .UseAutoIdentifiers(Markdig.Extensions.AutoIdentifiers.AutoIdentifierOptions.Default));
        });
}
