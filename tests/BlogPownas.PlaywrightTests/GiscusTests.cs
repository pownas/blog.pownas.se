using System.Text.Json;

namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class GiscusTests : BlogPageTest
{
    [TestMethod]
    public void GiscusTillaterBloggdomanerOchLokalUtveckling()
    {
        var configPath = Path.Combine(BlogTestServer.RepositoryRoot, "giscus.json");
        using var config = JsonDocument.Parse(File.ReadAllText(configPath));

        var origins = config.RootElement.GetProperty("origins")
            .EnumerateArray()
            .Select(origin => origin.GetString())
            .ToArray();
        CollectionAssert.Contains(origins, "https://blog.pownas.se");
        CollectionAssert.Contains(origins, "https://pownas.se");

        var localOriginPatterns = config.RootElement.GetProperty("originsRegex")
            .EnumerateArray()
            .Select(pattern => pattern.GetString()!)
            .ToArray();
        Assert.IsTrue(localOriginPatterns.Any(pattern =>
            Regex.IsMatch("http://localhost:4000", pattern) &&
            Regex.IsMatch("http://127.0.0.1:5187", pattern)));
    }

    [TestMethod]
    public async Task BloggpostAnvanderKanoniskUrlSomGiscusIdentifierare()
    {
        await NavigateAsync("/2026/06/16/open-telemetry/");

        var comments = Page.Locator("[data-giscus-comments]");
        await Expect(comments).ToHaveCountAsync(1);

        var script = comments.Locator("script[src='https://giscus.app/client.js']");
        await Expect(script).ToHaveAttributeAsync("data-repo", "pownas/blog.pownas.se");
        await Expect(script).ToHaveAttributeAsync("data-repo-id", "MDEwOlJlcG9zaXRvcnkyOTIxMDM4Nzg=");
        await Expect(script).ToHaveAttributeAsync("data-category", "General");
        await Expect(script).ToHaveAttributeAsync("data-category-id", "DIC_kwDOEWkmxs4DOP3N");
        await Expect(script).ToHaveAttributeAsync("data-mapping", "specific");
        await Expect(script).ToHaveAttributeAsync(
            "data-term",
            "https://blog.pownas.se/2026/06/16/open-telemetry/");
        await Expect(script).ToHaveAttributeAsync("data-input-position", "top");
        await Expect(script).ToHaveAttributeAsync("data-lang", "en");
        await Expect(script).ToHaveAttributeAsync("data-loading", "lazy");
        await Expect(Page.Locator("link[rel='canonical']")).ToHaveAttributeAsync(
            "href",
            "https://blog.pownas.se/2026/06/16/open-telemetry/");
        await Expect(Page.Locator("meta[property='og:url']")).ToHaveAttributeAsync(
            "content",
            "https://blog.pownas.se/2026/06/16/open-telemetry/");
    }

    [TestMethod]
    public async Task EngelskOversattningAnvanderOriginaletsGiscusTrad()
    {
        await NavigateAsync("/en/2026/06/16/open-telemetry-traces-and-spans-in-dotnet-10/");

        var comments = Page.Locator("[data-giscus-comments]");
        await Expect(comments).ToHaveCountAsync(1);
        await Expect(comments.Locator("h2")).ToHaveTextAsync("Comments");
        await Expect(comments.Locator("script[src='https://giscus.app/client.js']"))
            .ToHaveAttributeAsync("data-term", "https://blog.pownas.se/2026/06/16/open-telemetry/");
    }

    [TestMethod]
    public async Task EngelsktBlogginlaggVisarAIoversattningsnotisMedSvenskOriginalsida()
    {
        await NavigateAsync("/en/2026/06/16/open-telemetry-traces-and-spans-in-dotnet-10/");

        var notice = Page.Locator(".translation-notice");
        await Expect(notice).ToContainTextAsync("automatically translated from Swedish using AI");
        await Expect(notice.GetByRole(AriaRole.Link, new() { Name = "Read the Swedish original." }))
            .ToHaveAttributeAsync("href", "/2026/06/16/open-telemetry/");

        var marginTop = await notice.EvaluateAsync<double>(
            "element => parseFloat(getComputedStyle(element).marginTop)");
        Assert.IsTrue(marginTop > 0, "The translation notice should have spacing above it.");
    }

    [TestMethod]
    public async Task KommentarerHarSammaBreddSomArtikelnPaBredSkarm()
    {
        await Page.SetViewportSizeAsync(1440, 900);
        await NavigateAsync("/2026/06/16/open-telemetry/");

        var widths = await Page.EvaluateAsync<double[]>("""
            () => [
              document.querySelector('.post')?.getBoundingClientRect().width ?? 0,
              document.querySelector('.giscus-comments')?.getBoundingClientRect().width ?? 0
            ]
            """);

        Assert.IsTrue(widths[0] > 0, "The article should have a measurable width.");
        Assert.AreEqual(widths[0], widths[1], 1, "The comments should align with the article width.");
    }

    [TestMethod]
    public async Task EngelsktInlaggVisarIngenTomKodrutaForeKommentarerna()
    {
        await NavigateAsync("/en/2026/12/26/privacy-friendly-analytics-and-github-comments/");

        var lastCodeBlockHasContent = await Page.Locator(".post-content pre").Last
            .EvaluateAsync<bool>("element => element.textContent.trim().length > 0");

        Assert.IsTrue(lastCodeBlockHasContent, "The final code block should not be empty.");
    }

    [TestMethod]
    public async Task GiscusVisasIntePaSidorUtanBloggpost()
    {
        foreach (var path in new[] { "/", "/tag/dotnet/", "/alla-inlagg/" })
        {
            await NavigateAsync(path);
            await Expect(Page.Locator("[data-giscus-comments]")).ToHaveCountAsync(0);
        }
    }

    [TestMethod]
    public async Task VisarFelmeddelandeNarGiscusInteKanLaddas()
    {
        await Page.RouteAsync("https://giscus.app/client.js", route => route.AbortAsync());
        await NavigateAsync("/2026/06/16/open-telemetry/");

        var error = Page.Locator("[data-giscus-load-error]");
        await Expect(error).ToBeVisibleAsync();
        await Expect(error).ToHaveTextAsync(
            "Kommentarerna kunde inte laddas just nu. Försök igen senare.");
    }
}
