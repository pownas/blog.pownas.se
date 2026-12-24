namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class CloudflareAnalyticsTests : BlogPageTest
{
    [TestMethod]
    public async Task CloudflareSkriptLaddasInteILokalUtveckling()
    {
        await NavigateAsync("/");

        await Expect(Page.Locator("script[src='https://static.cloudflareinsights.com/beacon.min.js']")).ToHaveCountAsync(0);
    }
}
