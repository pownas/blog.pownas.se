namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class HeadingAnchorTests : BlogPageTest
{
    [TestMethod]
    public async Task RubrikerMedIdHarTillgangligaFragmentlankar()
    {
        const string postUrl = "/2026/07/14/kartlagg-systemlandskap-med-c4-modellen/";
        const string headingId = "c4-modellen-arkitekturens-svar-på-google-maps";
        await NavigateAsync(postUrl);

        var heading = Page.Locator($".post-content h2#{headingId}");
        var anchor = heading.Locator("a.heading-anchor");
        var headingText = heading.Locator(".heading-anchor-text");
        await Expect(anchor).ToHaveAttributeAsync("href", $"#{headingId}");
        await Expect(anchor).ToHaveAttributeAsync("aria-label", new Regex("Länka till rubriken"));
        await Expect(headingText).ToContainTextAsync("C4-modellen: Arkitekturens svar på Google Maps");

        var supportsHover = await Page.EvaluateAsync<bool>("() => window.matchMedia('(hover: hover)').matches");
        if (supportsHover)
        {
            await Expect(anchor).ToHaveCSSAsync("opacity", "0");
            await heading.HoverAsync();
            await Expect(anchor).ToHaveCSSAsync("opacity", "1");
        }
        else
        {
            await Expect(anchor).ToHaveCSSAsync("opacity", "1");
        }

        await anchor.FocusAsync();
        await Expect(anchor).ToHaveCSSAsync("opacity", "1");
        await anchor.ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex($"#{Regex.Escape(Uri.EscapeDataString(headingId))}$"));
    }

    [TestMethod]
    public async Task EngelskaRubriklankarHarEngelskaTillgangligaEtiketter()
    {
        await NavigateAsync("/en/2026/07/14/create-a-shared-system-landscape-with-c4/");

        var anchor = Page.Locator(".post-content h2 a.heading-anchor").First;
        await Expect(anchor).ToHaveAttributeAsync("aria-label", new Regex("^Link to heading"));
    }
}
