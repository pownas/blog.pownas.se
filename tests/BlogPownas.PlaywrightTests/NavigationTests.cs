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
    public async Task SprakvaexlingVisarEngelskSidaOchMatchandeInlagg()
    {
        await NavigateAsync("/en/");

        await Expect(Page.Locator("html")).ToHaveAttributeAsync("lang", "en");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Welcome to my blog" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Svenska" })).ToHaveAttributeAsync("href", "/");

        await NavigateAsync("/en/2024/12/03/htmlelement-dataset/");

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Using HTML data-* attributes and the DOM dataset property" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Svenska" })).ToHaveAttributeAsync(
            "href",
            "/2024/12/03/htmlelement-dataset/");

        await NavigateAsync("/en/2022/05/30/webbaserade-dotnet-verktyg/");

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Web-Based Tools for .NET!" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Svenska" })).ToHaveAttributeAsync(
            "href",
            "/2022/05/30/webbaserade-dotnet-verktyg/");
    }

    [TestMethod]
    public async Task EngelskSprakvaexlingAnvanderAutomatiskOversattningNarPostSaknarEngelskFil()
    {
        await NavigateAsync("/2024/11/23/javascript-datum/");

        var translateLink = Page.GetByRole(AriaRole.Link, new() { Name = "English (automatic translation)" });
        var href = await translateLink.GetAttributeAsync("href");

        Assert.IsNotNull(href);
        Assert.IsTrue(href.StartsWith("https://translate.google.com/translate?sl=sv&tl=en&u=", StringComparison.Ordinal));
        Assert.IsTrue(Uri.UnescapeDataString(href).Contains(
            "https://blog.pownas.se/2024/11/23/javascript-datum/",
            StringComparison.Ordinal));
    }

    [TestMethod]
    public async Task EngelsktArkivVisarOversaettningarOchAutomatiskaReservlaenkar()
    {
        await NavigateAsync("/en/all-posts/");

        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Web-Based Tools for .NET!" })).ToHaveAttributeAsync(
            "href",
            "/en/2022/05/30/webbaserade-dotnet-verktyg/");

        var automaticTranslationLink = Page.GetByRole(AriaRole.Link, new() { Name = "Read in English (Google Translate) »" }).First;
        await Expect(automaticTranslationLink).ToHaveAttributeAsync("href", new Regex("^https://translate\\.google\\.com/translate\\?sl=sv&tl=en&u="));
        Assert.IsTrue(await Page.Locator(".all-posts .post-card").CountAsync() > 2);
    }

    [TestMethod]
    public async Task SidfotenVisarVersionenFranVersionsfilen()
    {
        var version = File.ReadAllText(Path.Combine(BlogTestServer.RepositoryRoot, "version.txt")).Trim();

        await NavigateAsync("/");

        await Expect(Page.Locator(".site-footer .footer-version")).ToHaveTextAsync($"Version {version}");
        await Expect(Page.Locator(".site-footer .footer-version a")).ToHaveAttributeAsync(
            "href",
            $"https://github.com/pownas/blog.pownas.se/releases/tag/v{version}");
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
    public async Task StartsidanHallerUtdragOchMetadataSammanhallna()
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
