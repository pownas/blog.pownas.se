namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class ResponsiveLayoutTests : BlogPageTest
{
    private static readonly string[] FirstPageNumbers = ["1", "2", "3", "4", "5", "6", "7", "8"];
    private static readonly string[] MiddlePageNumbers = ["1", "2", "3", "4", "5", "6", "7", "8"];
    private static readonly string[] MobilePageNumbers = ["1", "2", "3", "4", "5", "8"];

    [TestMethod]
    [DataRow("/", "/sida/4/", "/sida/3/", "/sida/2/", "/sida/4/", false)]
    [DataRow("/en/", "/en/page/4/", "/en/page/3/", "/en/page/2/", "/en/page/4/", true)]
    public async Task PagineringVisarMaxNioSidnummerOchFlyttarFonstretMedAktuellSida(
        string firstPagePath,
        string middlePagePath,
        string mobilePagePath,
        string previousPagePath,
        string nextPagePath,
        bool isEnglish)
    {
        await NavigateAsync(firstPagePath);

        var pageNumbers = Page.Locator(".pagination .page-number, .pagination .current-page");
        await Expect(pageNumbers).ToHaveCountAsync(8);
        CollectionAssert.AreEqual(
            FirstPageNumbers,
            (await pageNumbers.AllInnerTextsAsync()).ToArray());
        await Expect(Page.Locator(".pagination .pagination-ellipsis")).ToHaveCountAsync(0);

        await NavigateAsync(middlePagePath);

        await Expect(pageNumbers).ToHaveCountAsync(8);
        CollectionAssert.AreEqual(
            MiddlePageNumbers,
            (await pageNumbers.AllInnerTextsAsync()).ToArray());
        await Expect(Page.Locator(".pagination .pagination-ellipsis")).ToHaveCountAsync(0);
        await Expect(Page.Locator(".pagination .current-page")).ToHaveTextAsync("4");

        await NavigateAsync(mobilePagePath);
        await Page.SetViewportSizeAsync(393, 851);
        var visibleMobilePageNumbers = await Page.Locator(".pagination .page-number, .pagination .current-page")
            .EvaluateAllAsync<string[]>("elements => elements.filter(element => getComputedStyle(element).display !== 'none' && getComputedStyle(element.parentElement).display !== 'none').map(element => element.textContent.trim())");
        CollectionAssert.AreEqual(MobilePageNumbers, visibleMobilePageNumbers);
        await Expect(Page.Locator(".pager")).ToHaveAttributeAsync("aria-label", isEnglish ? "Pagination" : "Paginering");
        await Expect(Page.Locator(".pagination .page-number").First).ToHaveAttributeAsync(
            "href", isEnglish ? "/en/" : "/");
        await Expect(Page.Locator(".pagination .previous-page")).ToBeVisibleAsync();
        await Expect(Page.Locator(".pagination .previous-page")).ToHaveAttributeAsync("href", previousPagePath);
        await Expect(Page.Locator(".pagination .next-page")).ToBeVisibleAsync();
        await Expect(Page.Locator(".pagination .next-page")).ToHaveAttributeAsync("href", nextPagePath);
    }

    [TestMethod]
    [DataRow("/")]
    [DataRow("/tag/dotnet/")]
    [DataRow("/2020/09/01/nyera/")]
    [DataRow("/2025/01/09/comparing-lists/")]
    [DataRow("/2026/04/26/dotnet-livscykel-hantering/")]
    [DataRow("/sida/2/")]
    [DataRow("/en/")]
    [DataRow("/en/page/2/")]
    public async Task SidanHarResponsivLayoutIAllaVyporterOchTeman(string url)
    {
        var viewports = new (int Width, int Height, bool IsMobile, bool HasTouch)[]
        {
            (1280, 720, false, false),
            (810, 1080, true, true),
            (393, 851, true, true)
        };

        foreach (var viewport in viewports)
        {
            foreach (var scheme in new[] { ColorScheme.Dark, ColorScheme.Light })
            {
                await using var context = await Browser.NewContextAsync(new BrowserNewContextOptions
                {
                    ViewportSize = new() { Width = viewport.Width, Height = viewport.Height },
                    IsMobile = viewport.IsMobile,
                    HasTouch = viewport.HasTouch,
                    ColorScheme = scheme
                });
                await using var page = await context.NewPageAsync();
                var response = await page.GotoAsync(new Uri(BlogTestServer.BaseUri, url).AbsoluteUri);

                Assert.IsNotNull(response);
                Assert.IsTrue(response.Status < 400, $"{url} returned HTTP {response.Status}.");
                await Expect(page.Locator("main h1").First).ToBeVisibleAsync();

                var expectedTheme = scheme == ColorScheme.Dark ? "dark" : "light";
                var actualTheme = await page.EvaluateAsync<string>("document.documentElement.dataset.theme");
                Assert.AreEqual(expectedTheme, actualTheme, $"Unexpected theme for {url} at {viewport.Width}px.");

                var layoutMetrics = await page.EvaluateAsync<double[]>("""
                    () => [
                      Math.max(document.documentElement.scrollWidth, document.body.scrollWidth),
                      document.documentElement.clientWidth,
                      document.querySelector('.site-title')?.getBoundingClientRect().width ?? 0,
                      document.querySelector('main')?.getBoundingClientRect().height ?? 0
                    ]
                    """);
                Assert.IsTrue(layoutMetrics[0] <= layoutMetrics[1] + 1,
                    $"{url} overflows horizontally by {layoutMetrics[0] - layoutMetrics[1]}px at {viewport.Width}px.");
                Assert.IsTrue(layoutMetrics[2] > 0, $"The site title is not visible on {url} at {viewport.Width}px.");
                Assert.IsTrue(layoutMetrics[3] > 0, $"The main content is not visible on {url} at {viewport.Width}px.");

                var titleWritingMode = await page.EvaluateAsync<string>(
                    "getComputedStyle(document.querySelector('.site-title')).writingMode");
                Assert.AreEqual("horizontal-tb", titleWritingMode,
                    $"The site title became vertical on {url} at {viewport.Width}px.");
            }
        }
    }
}
