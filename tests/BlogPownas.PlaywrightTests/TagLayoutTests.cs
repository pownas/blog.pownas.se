namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class TagLayoutTests : BlogPageTest
{
    [TestMethod]
    public async Task TaggsidansInlaggLiggerIEnLasbarKolumnPaDesktop()
    {
        await Page.SetViewportSizeAsync(1280, 900);
        await NavigateAsync("/tag/dotnet/");

        var postItems = Page.Locator(".tag-page > .post-list .post-item");
        await Expect(postItems.First).ToBeVisibleAsync();
        var leftEdges = await postItems.EvaluateAllAsync<double[]>("items => items.slice(0, 2).map(item => item.getBoundingClientRect().left)");
        Assert.AreEqual(2, leftEdges.Length);
        Assert.IsTrue(Math.Abs(leftEdges[0] - leftEdges[1]) <= 1);
        await Expect(Page.Locator(".tag-page .home-link")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task TaggsidanRymsIEnMobilvy()
    {
        await Page.SetViewportSizeAsync(390, 844);
        await NavigateAsync("/tag/dotnet/");

        var horizontalOverflow = await Page.EvaluateAsync<int>(
            "() => Math.max(document.documentElement.scrollWidth, document.body.scrollWidth) - document.documentElement.clientWidth");
        Assert.IsTrue(horizontalOverflow <= 1, $"The tag page overflows horizontally by {horizontalOverflow}px.");

        var postLink = Page.Locator(".tag-page .post-item h3 a").First;
        await Expect(postLink).ToBeVisibleAsync();
        var linkBounds = await postLink.BoundingBoxAsync();
        Assert.IsNotNull(linkBounds);
        Assert.IsTrue(linkBounds.X >= 0);
        Assert.IsTrue(linkBounds.X + linkBounds.Width <= 391);
    }
}
