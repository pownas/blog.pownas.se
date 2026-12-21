namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class AllPostsTests : BlogPageTest
{
    [TestMethod]
    public async Task AllaInlaggVisarPostkortOchEnRubrik()
    {
        await NavigateAsync("/alla-inlagg/");

        var heading = Page.Locator(".all-posts > .page-heading");
        await Expect(heading).ToHaveCountAsync(1);
        await Expect(heading).ToHaveTextAsync("Alla inlägg");
        await Expect(Page.Locator("main > .wrapper > article.post > .post-header")).ToHaveCountAsync(0);

        var postCards = Page.Locator(".all-posts > .post-list > li > .post-card");
        await Expect(postCards.First).ToBeVisibleAsync();
        Assert.IsTrue(await postCards.CountAsync() > 12, "The all-posts page should list more than twelve posts.");
        await Expect(postCards.First.Locator(".post-meta")).ToBeVisibleAsync();
        await Expect(postCards.First.Locator("h3 a")).ToBeVisibleAsync();
        await Expect(postCards.First.Locator(".post-excerpt")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task InlaggskortRymsIEnMobilvy()
    {
        await Page.SetViewportSizeAsync(390, 844);
        await NavigateAsync("/alla-inlagg/");

        var horizontalOverflow = await Page.EvaluateAsync<int>(
            "() => Math.max(document.documentElement.scrollWidth, document.body.scrollWidth) - document.documentElement.clientWidth");
        Assert.IsTrue(horizontalOverflow <= 1, $"The page overflows horizontally by {horizontalOverflow}px.");
    }
}
