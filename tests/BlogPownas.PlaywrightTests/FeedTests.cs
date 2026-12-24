namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class FeedTests : BlogPageTest
{
    [TestMethod]
    public async Task FeedPublicerasPaDenKanoniskaAdressen()
    {
        var response = await NavigateAsync("/feed.xml");

        Assert.IsNotNull(response);
        Assert.AreEqual(200, response.Status);
        StringAssert.Contains(await response.HeaderValueAsync("content-type"), "application/rss+xml");
        StringAssert.Contains(await response.TextAsync(), "<rss");

        await NavigateAsync("/");
        await Expect(Page.Locator("link[rel='alternate'][type='application/rss+xml']"))
            .ToHaveAttributeAsync("href", "/feed.xml");
    }
}
