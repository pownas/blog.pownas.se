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
        await Expect(Page.Locator(".site-footer a[href='/feed.xml']")).ToHaveTextAsync("RSS-flöde");
    }

    [TestMethod]
    public async Task EngelsktFeedInnehallerEngelskaPosterOchSpraklankning()
    {
        var response = await NavigateAsync("/en/feed.xml");

        Assert.IsNotNull(response);
        Assert.AreEqual(200, response.Status);
        StringAssert.Contains(await response.HeaderValueAsync("content-type"), "application/rss+xml");
        var content = await response.TextAsync();
        StringAssert.Contains(content, "Pownas blog");
        StringAssert.Contains(content, "/en/2026/12/26/privacy-friendly-analytics-and-github-comments/");

        await NavigateAsync("/en/");
        await Expect(Page.Locator("link[rel='alternate'][type='application/rss+xml']"))
            .ToHaveAttributeAsync("href", "/en/feed.xml");
        await Expect(Page.Locator(".site-footer a[href='/en/feed.xml']")).ToHaveTextAsync("RSS feed");
    }
}
