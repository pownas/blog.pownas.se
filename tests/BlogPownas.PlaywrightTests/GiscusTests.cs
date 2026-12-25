namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class GiscusTests : BlogPageTest
{
    [TestMethod]
    public async Task BloggpostAnvanderKanoniskUrlSomGiscusIdentifierare()
    {
        await NavigateAsync("/2026/06/16/open-telemetry/");

        var comments = Page.Locator("[data-giscus-comments]");
        await Expect(comments).ToHaveCountAsync(1);

        var script = comments.Locator("script[src='https://giscus.app/client.js']");
        await Expect(script).ToHaveAttributeAsync("data-repo", "pownas/blog.pownas.se");
        await Expect(script).ToHaveAttributeAsync("data-repo-id", "R_kgDOEWkmxs4");
        await Expect(script).ToHaveAttributeAsync("data-category", "General");
        await Expect(script).ToHaveAttributeAsync("data-category-id", "DIC_kwDOEWkmxs4DOP3N");
        await Expect(script).ToHaveAttributeAsync("data-mapping", "specific");
        await Expect(script).ToHaveAttributeAsync(
            "data-term",
            "https://blog.pownas.se/2026/06/16/open-telemetry/");
        await Expect(Page.Locator("link[rel='canonical']")).ToHaveAttributeAsync(
            "href",
            "https://blog.pownas.se/2026/06/16/open-telemetry/");
        await Expect(Page.Locator("meta[property='og:url']")).ToHaveAttributeAsync(
            "content",
            "https://blog.pownas.se/2026/06/16/open-telemetry/");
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
