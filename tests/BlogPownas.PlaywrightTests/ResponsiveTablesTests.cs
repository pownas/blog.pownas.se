namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class ResponsiveTablesTests : BlogPageTest
{
    [TestMethod]
    public async Task MarkdownOchHtmlTabellerRullarUtanAttBreddaSidan()
    {
        await NavigateAsync("/2026/07/19/bemastra-net10-options-pattern/");

        var markdownTable = Page.Locator(".post-content table").First;
        await Expect(markdownTable).ToBeVisibleAsync();
        await Expect(markdownTable).ToHaveCSSAsync("display", "block");
        await Expect(markdownTable).ToHaveCSSAsync("overflow-x", "auto");

        await Page.Locator(".post-content").EvaluateAsync<bool>("""
            postContent => {
              const table = document.createElement('table');
              const row = table.insertRow();
              table.dataset.responsiveTableTest = 'true';
              for (let index = 0; index < 8; index += 1) {
                const cell = row.insertCell();
                cell.textContent = `Wide table column ${index}`;
                cell.style.whiteSpace = 'nowrap';
              }
              postContent.appendChild(table);
              return true;
            }
            """);

        var htmlTable = Page.Locator("[data-responsive-table-test]");
        await Expect(htmlTable).ToHaveCSSAsync("display", "block");
        await Expect(htmlTable).ToHaveCSSAsync("overflow-x", "auto");

        var dimensions = await htmlTable.EvaluateAsync<int[]>(
            "table => [table.clientWidth, table.scrollWidth, table.parentElement?.clientWidth ?? 0, document.documentElement.scrollWidth, document.documentElement.clientWidth]");
        Assert.IsTrue(dimensions[1] > dimensions[0], "The generated table should scroll horizontally.");
        Assert.IsTrue(dimensions[0] <= dimensions[2], "The table should remain within its content container.");
        Assert.IsTrue(dimensions[3] <= dimensions[4] + 1, "The document should not overflow horizontally.");
    }

    [TestMethod]
    public async Task IncidensmatrisOchHemlankFungerarIAllaVyportar()
    {
        await NavigateAsync("/2026/11/28/avancerad-mjukvaruarkitektur-residuality/");

        var matrix = Page.Locator(".post-content table.incidence-matrix");
        var componentHeadings = matrix.Locator("thead th:not(:first-child)");
        var homepageNavLink = Page.Locator("#site-navigation > a.page-link[href='/']");
        await Expect(matrix).ToBeVisibleAsync();
        await Expect(componentHeadings).ToHaveCountAsync(7);
        await Expect(componentHeadings.First).ToHaveCSSAsync("writing-mode", "vertical-rl");
        await Expect(homepageNavLink).ToHaveAttributeAsync("href", "/");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Till bloggens startsida" })).ToHaveAttributeAsync("href", "/");

        await Page.SetViewportSizeAsync(375, 812);
        await Page.Locator(".nav-toggle").ClickAsync();
        await Expect(homepageNavLink).ToBeVisibleAsync();
        await Expect(homepageNavLink).ToHaveAccessibleNameAsync("Bloggens startsida");
        await Expect(componentHeadings.First).ToHaveCSSAsync("writing-mode", "vertical-rl");
        await Expect(matrix).ToHaveCSSAsync("overflow-x", "auto");

        var dimensions = await matrix.EvaluateAsync<int[]>(
            "table => [table.clientWidth, table.scrollWidth, document.documentElement.scrollWidth, document.documentElement.clientWidth]");
        Assert.IsTrue(dimensions[1] > dimensions[0], "The incidence matrix should scroll horizontally.");
        Assert.IsTrue(dimensions[2] <= dimensions[3] + 1, "The mobile document should not overflow horizontally.");
    }
}
