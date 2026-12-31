using BlogPownas.Data;
using System.Security.Cryptography;

namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class NavigationTests : BlogPageTest
{
    [TestMethod]
    public async Task BloggOchHuvudsajtHarSkildaTillgangligaLankar()
    {
        await NavigateAsync("/");

        var blogHomeLink = Page.GetByRole(AriaRole.Link, new() { Name = "Bloggens startsida", Exact = true });
        var mainSiteNavLink = Page.GetByRole(AriaRole.Link, new() { Name = "Huvudsajt: pownas.se", Exact = true });
        await Expect(blogHomeLink).ToHaveAttributeAsync("href", "/");
        await Expect(mainSiteNavLink).ToHaveAttributeAsync("href", "https://pownas.se/");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Till bloggens startsida" })).ToHaveAttributeAsync("href", "/");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Till huvudsajten pownas.se" })).ToHaveAttributeAsync("href", "https://pownas.se/");
    }

    [TestMethod]
    public async Task EngelskMenyOchSidfotAnvanderEngelskaTexter()
    {
        await Page.SetViewportSizeAsync(375, 812);
        await NavigateAsync("/en/");

        Assert.AreEqual("Welcome to my blog — Pownas blog", await Page.TitleAsync());
        await Expect(Page.Locator("head meta[name='description']")).ToHaveCountAsync(1);
        await Expect(Page.Locator(".site-title")).ToHaveTextAsync("Pownas blog");
        await Expect(Page.Locator(".site-footer .footer-heading")).ToHaveTextAsync("Pownas blog");
        await Expect(Page.Locator(".site-footer .footer-col-3"))
            .ToContainTextAsync("Posts about programming, technology, projects and life.");
        await Expect(Page.Locator(".site-footer .footer-copyright"))
            .ToContainTextAsync("Pownas. All rights reserved.");

        var navToggle = Page.Locator(".nav-toggle");
        await Expect(navToggle).ToContainTextAsync("Menu");
        await Expect(navToggle).ToHaveAttributeAsync("aria-label", "Open menu");

        await navToggle.ClickAsync();

        await Expect(navToggle).ToContainTextAsync("Close");
        await Expect(navToggle).ToHaveAttributeAsync("aria-label", "Close menu");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Main site: pownas.se", Exact = true }))
            .ToHaveAttributeAsync("href", "https://pownas.se/en/");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Visit the main site pownas.se", Exact = true }))
            .ToHaveAttributeAsync("href", "https://pownas.se/en/");
    }

    [TestMethod]
    public async Task StatiskaTillgangarHarInnehallshasharOchKanHamtas()
    {
        await NavigateAsync("/");

        var assets = new (string Selector, string Attribute, string UrlPath, string RelativePath)[]
        {
            (
                "link[rel='stylesheet']",
                "href",
                "/assets/css/site.css",
                Path.Combine("assets", "css", "site.css")),
            (
                "body",
                "data-mermaid-src",
                "/assets/js/mermaid.min.js",
                Path.Combine("assets", "js", "mermaid.min.js")),
            (
                "script[src^='/assets/js/blog.js']",
                "src",
                "/assets/js/blog.js",
                Path.Combine("assets", "js", "blog.js"))
        };
        using var client = new HttpClient();

        foreach (var asset in assets)
        {
            var url = await Page.Locator(asset.Selector).GetAttributeAsync(asset.Attribute);
            Assert.IsNotNull(url);

            var assetUri = new Uri(new Uri(Page.Url), url);
            Assert.IsTrue(assetUri.Query.StartsWith("?v=", StringComparison.Ordinal));
            Assert.AreEqual(asset.UrlPath, assetUri.AbsolutePath);

            var physicalPath = Path.Combine(
                BlogTestServer.RepositoryRoot,
                "BlogPownas",
                "wwwroot",
                asset.RelativePath);
            var expectedHash = Convert.ToHexString(
                SHA256.HashData(await File.ReadAllBytesAsync(physicalPath))).ToLowerInvariant()[..16];
            Assert.AreEqual(expectedHash, assetUri.Query[3..]);

            using var response = await client.GetAsync(assetUri);
            Assert.AreEqual(200, (int)response.StatusCode);
        }
    }

    [TestMethod]
    public async Task NotFoundSidanLokaliserasEfterDenBegardaSprakvagen()
    {
        var englishResponse = await NavigateAsync("/en/not-a-real-page/");

        Assert.IsNotNull(englishResponse);
        Assert.AreEqual(404, englishResponse.Status);
        await Expect(Page.Locator("html")).ToHaveAttributeAsync("lang", "en");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Page not found" })).ToBeVisibleAsync();
        await Expect(Page.GetByText("The address you tried to reach does not exist.")).ToBeVisibleAsync();
        await Expect(Page.Locator(".site-title")).ToHaveAttributeAsync("href", "/en/");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Svenska" })).ToHaveAttributeAsync("href", "/");

        var swedishResponse = await NavigateAsync("/this-page-does-not-exist/");

        Assert.IsNotNull(swedishResponse);
        Assert.AreEqual(404, swedishResponse.Status);
        await Expect(Page.Locator("html")).ToHaveAttributeAsync("lang", "sv");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Sidan hittades inte" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "English" })).ToHaveAttributeAsync("href", "/en/");
    }

    [TestMethod]
    public async Task SprakvaexlingVisarEngelskSidaOchMatchandeInlagg()
    {
        await NavigateAsync("/en/");

        await Expect(Page.Locator("html")).ToHaveAttributeAsync("lang", "en");
        await Expect(Page.Locator(".site-title")).ToHaveAttributeAsync("href", "/en/");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Welcome to my blog" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Svenska" })).ToHaveAttributeAsync("href", "/");

        await NavigateAsync("/en/all-posts/");

        var translatedDatasetHref = await Page.Locator(".all-posts a[href^='/en/2024/12/03/']").First.GetAttributeAsync("href");
        Assert.IsNotNull(translatedDatasetHref);
        Assert.IsTrue(translatedDatasetHref.StartsWith("/en/2024/12/03/", StringComparison.Ordinal));
        await NavigateAsync(translatedDatasetHref);

        await Expect(Page.Locator(".post-title")).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Svenska" })).ToHaveAttributeAsync(
            "href",
            "/2024/12/03/htmlelement-dataset/");

        await NavigateAsync("/en/all-posts/");

        var translatedToolsHref = await Page.Locator(".all-posts a[href^='/en/2022/05/30/']").First.GetAttributeAsync("href");
        Assert.IsNotNull(translatedToolsHref);
        Assert.IsTrue(translatedToolsHref.StartsWith("/en/2022/05/30/", StringComparison.Ordinal));
        Assert.IsFalse(translatedToolsHref.Contains("webbaserade-dotnet-verktyg", StringComparison.Ordinal));
        await NavigateAsync(translatedToolsHref);

        await Expect(Page.Locator(".post-title")).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Svenska" })).ToHaveAttributeAsync(
            "href",
            "/2022/05/30/webbaserade-dotnet-verktyg/");
    }

    [TestMethod]
    public async Task SprakvaexlingFungerarForArkivOchPagineringOchMarkerarAktivtSprak()
    {
        await NavigateAsync("/alla-inlagg/");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "English" }))
            .ToHaveAttributeAsync("href", "/en/all-posts/");
        await Expect(Page.Locator(".language-switch a[aria-current='page']")).ToHaveTextAsync("SV");

        await NavigateAsync("/en/all-posts/");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Svenska" }))
            .ToHaveAttributeAsync("href", "/alla-inlagg/");
        await Expect(Page.Locator(".language-switch a[aria-current='page']")).ToHaveTextAsync("EN");

        var activeBackground = await Page.Locator(".language-switch a[aria-current='page']")
            .EvaluateAsync<string>("element => getComputedStyle(element).backgroundColor");
        var inactiveBackground = await Page.Locator(".language-switch a:not([aria-current='page'])")
            .EvaluateAsync<string>("element => getComputedStyle(element).backgroundColor");
        Assert.AreNotEqual(inactiveBackground, activeBackground, "The active language should have a distinct background.");

        await NavigateAsync("/sida/2/");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "English" }))
            .ToHaveAttributeAsync("href", "/en/page/2/");

        await NavigateAsync("/en/page/2/");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Svenska" }))
            .ToHaveAttributeAsync("href", "/sida/2/");
    }

    [TestMethod]
    public async Task EngelskaTemaväxlarenBehållerEngelskaEtiketterEfterJavaScriptInitiering()
    {
        await NavigateAsync("/en/");

        var themeToggle = Page.Locator(".theme-toggle--nav");
        await Expect(themeToggle).ToContainTextAsync("Toggle theme");
        await Expect(themeToggle).ToHaveAttributeAsync("aria-label", new Regex("^Switch to (light|dark) theme$"));

        await themeToggle.ClickAsync();

        await Expect(themeToggle).ToContainTextAsync("Toggle theme");
        await Expect(themeToggle).ToHaveAttributeAsync("aria-label", new Regex("^Switch to (light|dark) theme$"));
    }

    [TestMethod]
    public void GoogleTranslateReservlankAnvaenderPostensKanoniskaUrl()
    {
        var href = WebPageTranslation.GoogleTranslateEnglish(
            "https://blog.pownas.se",
            "/2024/11/23/javascript-datum");

        Assert.AreEqual(
            "https://translate.google.com/translate?sl=sv&tl=en&u=https%3A%2F%2Fblog.pownas.se%2F2024%2F11%2F23%2Fjavascript-datum%2F",
            href);
    }

    [TestMethod]
    public async Task SprakvaexlingVisarEngelskSammanfattningNarKalltextInteOversatts()
    {
        await NavigateAsync("/en/all-posts/");

        var seoTranslationLink = Page.Locator(".all-posts a[href^='/en/2025/01/06/']");
        await Expect(seoTranslationLink).ToHaveCountAsync(2);
        await Expect(seoTranslationLink.First).ToHaveAttributeAsync("href", "/en/2025/01/06/seo-metadata-overview/");

        await NavigateAsync("/2025/01/06/seo-metadata-info/");

        var englishLink = Page.GetByRole(AriaRole.Link, new() { Name = "English" });
        await Expect(englishLink).ToHaveAttributeAsync("href", "/en/2025/01/06/seo-metadata-overview/");
        await englishLink.ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "SEO: Search Engine Optimization Metadata Tags" })).ToBeVisibleAsync();
        await Expect(Page.Locator("html")).ToHaveAttributeAsync("lang", "en");
    }

    [TestMethod]
    public async Task EngelsktArkivListarAllaSvenskaPosterOchHarNativeEngelskaUrlSluggar()
    {
        await NavigateAsync("/en/all-posts/");

        var sourceCount = Directory.GetFiles(
            Path.Combine(BlogTestServer.RepositoryRoot, "BlogPownas", "Data", "Posts"),
            "*.md").Length;
        Assert.AreEqual(sourceCount, await Page.Locator(".all-posts .post-card").CountAsync());

        var translatedToolsHref = await Page.Locator(".all-posts a[href^='/en/2022/05/30/']").First.GetAttributeAsync("href");
        Assert.IsNotNull(translatedToolsHref);
        Assert.IsTrue(translatedToolsHref.StartsWith("/en/2022/05/30/", StringComparison.Ordinal));
        Assert.IsFalse(translatedToolsHref.Contains("webbaserade-dotnet-verktyg", StringComparison.Ordinal));
    }

    [TestMethod]
    public async Task SidfotenVisarVersionenFranVersionsfilen()
    {
        var version = File.ReadAllText(Path.Combine(BlogTestServer.RepositoryRoot, "version.txt")).Trim();

        await NavigateAsync("/");

        await Expect(Page.Locator(".site-footer .footer-version")).ToHaveTextAsync($"Version {version}");
        await Expect(Page.Locator(".site-footer .footer-version a")).ToHaveAttributeAsync(
            "href",
            "https://github.com/pownas/blog.pownas.se/blob/main/CHANGELOG.md");
    }

    [TestMethod]
    public async Task MobilmenyArStangdFranStartOchStoderTangentbord()
    {
        await Page.SetViewportSizeAsync(375, 812);
        await NavigateAsync("/");

        var navToggle = Page.Locator(".nav-toggle");
        await Expect(navToggle).ToBeVisibleAsync();
        await Expect(navToggle).ToContainTextAsync("Meny");
        await Expect(navToggle).ToHaveAttributeAsync("aria-expanded", "false");
        await Expect(Page.Locator("#site-navigation")).ToBeHiddenAsync();

        await navToggle.ClickAsync();
        await Expect(navToggle).ToContainTextAsync("Stäng");
        var navigation = Page.Locator("#site-navigation");
        await Expect(navigation).ToBeVisibleAsync();
        await Expect(Page.Locator("body")).ToHaveClassAsync(new Regex("menu-open"));
        await Expect(Page.Locator("#tag-dropdown")).ToBeHiddenAsync();
        await Expect(Page.Locator("#recent-posts-dropdown")).ToBeHiddenAsync();

        var navigationBounds = await navigation.BoundingBoxAsync();
        Assert.IsNotNull(navigationBounds);
        Assert.IsTrue(navigationBounds.Height > 150);
        Assert.IsTrue(navigationBounds.Width - 375 <= 1);

        var horizontalOverflow = await Page.EvaluateAsync<int>(
            "() => Math.max(document.documentElement.scrollWidth, document.body.scrollWidth) - document.documentElement.clientWidth");
        Assert.IsTrue(horizontalOverflow <= 1, $"The mobile page overflows horizontally by {horizontalOverflow}px.");

        var tagsToggle = Page.Locator(".dropdown-toggle").First;
        await tagsToggle.FocusAsync();
        await Page.Keyboard.PressAsync("Enter");
        await Expect(tagsToggle).ToHaveAttributeAsync("aria-expanded", "true");
        await Expect(Page.Locator("#tag-dropdown a").First).ToBeVisibleAsync();

        await Page.Keyboard.PressAsync("Escape");
        await Expect(tagsToggle).ToHaveAttributeAsync("aria-expanded", "false");
        await Expect(Page.Locator("#tag-dropdown")).ToBeHiddenAsync();

        var recentPostsToggle = Page.Locator(".dropdown-toggle").Nth(1);
        await recentPostsToggle.ScrollIntoViewIfNeededAsync();
        await tagsToggle.ClickAsync();
        await Expect(Page.Locator("#tag-dropdown")).ToBeVisibleAsync();
        await Expect(recentPostsToggle).ToBeVisibleAsync();
        await recentPostsToggle.ClickAsync();
        await Expect(recentPostsToggle).ToHaveAttributeAsync("aria-expanded", "true");
        await Expect(tagsToggle).ToHaveAttributeAsync("aria-expanded", "false");

        var recentPostsDropdown = Page.Locator("#recent-posts-dropdown");
        await Expect(recentPostsDropdown).ToBeVisibleAsync();
        await Expect(recentPostsDropdown.Locator("a")).ToHaveCountAsync(11);
        Assert.IsTrue(await recentPostsDropdown.EvaluateAsync<bool>("dropdown => dropdown.scrollHeight > dropdown.clientHeight"));
        Assert.IsTrue(await recentPostsDropdown.EvaluateAsync<bool>("dropdown => { dropdown.scrollTop = dropdown.scrollHeight; return dropdown.scrollTop > 0; }"));

        var scrollGestureClickPrevented = await recentPostsDropdown.EvaluateAsync<bool>("""
            dropdown => {
              const pointerEvent = (type, clientY) => new PointerEvent(type, {
                bubbles: true,
                cancelable: true,
                pointerType: 'touch',
                clientX: 20,
                clientY,
              });
              dropdown.dispatchEvent(pointerEvent('pointerdown', 100));
              dropdown.dispatchEvent(pointerEvent('pointermove', 70));
              dropdown.dispatchEvent(pointerEvent('pointerup', 70));
              const click = new MouseEvent('click', { bubbles: true, cancelable: true });
              dropdown.querySelector('a')?.dispatchEvent(click);
              return click.defaultPrevented;
            }
            """);
        Assert.IsTrue(scrollGestureClickPrevented);
        await Expect(recentPostsToggle).ToHaveAttributeAsync("aria-expanded", "true");
        await Expect(Page.Locator("body")).ToHaveClassAsync(new Regex("menu-open"));
        await Expect(Page.Locator(".theme-toggle--nav")).ToBeVisibleAsync();

        await Page.Keyboard.PressAsync("Escape");
        await Expect(recentPostsToggle).ToHaveAttributeAsync("aria-expanded", "false");
        await Page.Keyboard.PressAsync("Escape");
        await Expect(navToggle).ToHaveAttributeAsync("aria-expanded", "false");
        await Expect(navToggle).ToContainTextAsync("Meny");
    }

    [TestMethod]
    public async Task SkrivbordsmenyHarPlatsOchTemaväxlingÄrTillganglig()
    {
        await Page.SetViewportSizeAsync(1440, 900);
        await NavigateAsync("/");

        await Expect(Page.Locator(".nav-toggle")).ToBeHiddenAsync();
        var recentPostsToggle = Page.Locator(".dropdown-toggle").Nth(1);
        await recentPostsToggle.ClickAsync();
        await Expect(recentPostsToggle).ToHaveAttributeAsync("aria-expanded", "true");

        var recentPostsDropdown = Page.Locator("#recent-posts-dropdown");
        await Expect(recentPostsDropdown.Locator("a")).ToHaveCountAsync(11);
        Assert.IsTrue(await recentPostsDropdown.EvaluateAsync<bool>("dropdown => dropdown.scrollHeight > dropdown.clientHeight"));

        var dropdownBounds = await recentPostsDropdown.BoundingBoxAsync();
        Assert.IsNotNull(dropdownBounds);
        Assert.IsTrue(dropdownBounds.X >= 0);
        Assert.IsTrue(dropdownBounds.X + dropdownBounds.Width <= 1441);

        await Page.Keyboard.PressAsync("Escape");
        await Expect(recentPostsToggle).ToHaveAttributeAsync("aria-expanded", "false");
        var themeToggle = Page.Locator(".theme-toggle--nav");
        await Expect(themeToggle).ToBeVisibleAsync();
        await themeToggle.FocusAsync();
        await Page.Keyboard.PressAsync("Enter");
        await Expect(Page.Locator("html")).ToHaveAttributeAsync("data-theme", new Regex("dark|light"));

        await recentPostsToggle.ClickAsync();
        await Page.Locator("main").ClickAsync(new LocatorClickOptions { Position = new Position { X = 10, Y = 300 } });
        await Expect(recentPostsToggle).ToHaveAttributeAsync("aria-expanded", "false");
        await Expect(recentPostsDropdown).ToBeHiddenAsync();
    }

    [TestMethod]
    public async Task StartsidanHellerUtdragOchMetadataSammanhallna()
    {
        await NavigateAsync("/");

        var largestExcerptToFooterGap = await Page.Locator(".home .post-card").EvaluateAllAsync<double>("cards => Math.max(...cards.map(card => card.querySelector('.post-footer').getBoundingClientRect().top - card.querySelector('.post-excerpt').getBoundingClientRect().bottom))");
        Assert.IsTrue(largestExcerptToFooterGap < 100, $"The largest excerpt-to-footer gap was {largestExcerptToFooterGap}px.");
    }

    [TestMethod]
    public async Task LayoutAnpassasTillMobilVikbarSurfplattaOchDesktop()
    {
        await Page.SetViewportSizeAsync(390, 844);
        await NavigateAsync("/");
        await Expect(Page.Locator(".nav-toggle")).ToBeVisibleAsync();
        await Expect(Page.Locator("#site-navigation")).ToBeHiddenAsync();

        var viewports = new (string Name, int Width, int Height)[]
        {
            ("phone portrait", 390, 844),
            ("phone landscape", 844, 390),
            ("foldable portrait", 744, 1133),
            ("foldable landscape", 1133, 744),
            ("iPad portrait", 820, 1180),
            ("iPad Duo landscape", 1024, 768),
            ("iPad landscape", 1180, 820),
            ("desktop portrait", 1280, 1024),
            ("desktop breakpoint", 1321, 900),
            ("desktop wide", 1440, 900)
        };

        foreach (var viewport in viewports)
        {
            await Page.SetViewportSizeAsync(viewport.Width, viewport.Height);
            var compactNavigation = viewport.Width <= 900 || (viewport.Height > viewport.Width && viewport.Width <= 1050);
            var navToggle = Page.Locator(".nav-toggle");
            var navigation = Page.Locator("#site-navigation");
            if (compactNavigation)
            {
                await Expect(navToggle).ToBeVisibleAsync();
                await Expect(navigation).ToBeHiddenAsync();
            }
            else
            {
                await Expect(navToggle).ToBeHiddenAsync();
                await Expect(navigation).ToBeVisibleAsync();
            }

            var bounds = await Page.EvaluateAsync<double[]>("""
                () => {
                  const title = document.querySelector('.site-title').getBoundingClientRect();
                  const nav = document.querySelector('.site-nav').getBoundingClientRect();
                  const card = document.querySelector('.home .post-card').getBoundingClientRect();
                  return [title.height, title.right, nav.left, nav.right, card.left, card.right, document.documentElement.scrollWidth];
                }
                """);
            Assert.IsTrue(bounds[0] < 60, $"{viewport.Name}: site title height is {bounds[0]}px.");
            Assert.IsTrue(bounds[1] <= bounds[2] + 1, $"{viewport.Name}: site title overlaps navigation.");
            Assert.IsTrue(bounds[3] <= viewport.Width + 1, $"{viewport.Name}: navigation exceeds the viewport.");
            Assert.IsTrue(bounds[4] >= 0, $"{viewport.Name}: post card starts outside the viewport.");
            Assert.IsTrue(bounds[5] <= viewport.Width + 1, $"{viewport.Name}: post card exceeds the viewport.");
            Assert.IsTrue(bounds[6] <= viewport.Width + 1, $"{viewport.Name}: document overflows horizontally.");
        }
    }
}
