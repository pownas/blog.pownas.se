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
