namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class PostTagLayoutTests : BlogPageTest
{
    [TestMethod]
    public async Task TaggarPaEnskildSidaVisasSomSeparataEtiketter()
    {
        await NavigateAsync("/2026/10/02/dotnet-11-nyheter/");

        var tags = Page.Locator(".post-tags .tag-link");
        await Expect(tags).ToHaveCountAsync(4);
        await Expect(Page.Locator(".post-tags")).ToHaveCSSAsync("gap", "12px");
        await Expect(tags.First).ToHaveCSSAsync("border-radius", "999px");
    }
}
