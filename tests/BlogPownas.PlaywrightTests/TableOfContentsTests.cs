namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class TableOfContentsTests : BlogPageTest
{
    private const string PostUrl = "/2026/07/14/kartlagg-systemlandskap-med-c4-modellen/";

    [TestMethod]
    public async Task InnehallsforteckningenByggerEnTillgangligHierarkiOchMarkerarAktivtAvsnitt()
    {
        await Page.SetViewportSizeAsync(1440, 900);
        await NavigateAsync(PostUrl);

        var navigation = Page.Locator("#post-toc-navigation");
        var tocLinks = Page.Locator(".post-toc__link");
        await Expect(navigation).ToBeVisibleAsync();
        await Expect(Page.Locator(".post-toc__list > li > .post-toc__link").First).ToBeVisibleAsync();
        await Expect(Page.Locator(".post-toc__sublist > li").First).ToBeVisibleAsync();

        var headingCoverage = await Page.EvaluateAsync<bool>("""
            () => {
              const headings = Array.from(document.querySelectorAll(
                '.post.h-entry .post-title, .post.h-entry .post-content h1, .post.h-entry .post-content h2, .post.h-entry .post-content h3, .post.h-entry .post-content h4, .post.h-entry .post-content h5'
              ));
              const links = Array.from(document.querySelectorAll('.post-toc__link'));
              return headings.length === links.length &&
                links.every(link => document.getElementById(link.dataset.headingId));
            }
            """);
        Assert.IsTrue(headingCoverage, "The table of contents should link to every h1–h5 heading and no other heading levels.");

        var heading = Page.Locator(".post-content h2[id]").Nth(1);
        var headingId = await heading.GetAttributeAsync("id");
        Assert.IsNotNull(headingId);
        await heading.EvaluateAsync("""
            heading => {
              window.scrollTo(0, heading.getBoundingClientRect().top + window.scrollY - 80);
              window.dispatchEvent(new Event('scroll'));
            }
            """);
        await Expect(Page.Locator(".post-toc__link[aria-current='location']")).ToHaveAttributeAsync("data-heading-id", headingId);
        await Expect(tocLinks).Not.ToHaveCountAsync(0);
    }

    [TestMethod]
    public async Task EngelskPostVisarEngelskInnehallsforteckning()
    {
        await Page.SetViewportSizeAsync(1440, 900);
        await NavigateAsync("/en/2026/07/14/create-a-shared-system-landscape-with-c4/");

        await Expect(Page.Locator("#post-toc-heading")).ToHaveTextAsync("Page content");
        await Expect(Page.Locator("[data-post-toc-close]")).ToHaveAttributeAsync("aria-label", "Close table of contents");
        Assert.IsTrue(await Page.Locator(".post-toc__link").CountAsync() > 1);
        await Expect(Page.Locator(".post-tags .tag-link").First).ToHaveAttributeAsync("href", new Regex("^/en/tag/"));
    }

    [TestMethod]
    public async Task RubrikPaNivaFemLankasUnderNivaFyraOchFoljsVidScrollning()
    {
        await Page.SetViewportSizeAsync(1440, 900);
        await Page.AddInitScriptAsync("""
            document.addEventListener('DOMContentLoaded', () => {
              const parent = document.querySelector('.post-content h2');
              const h4 = document.createElement('h4');
              h4.id = 'test-level-four';
              h4.textContent = 'Level four';
              const h5 = document.createElement('h5');
              h5.id = 'test-level-five';
              h5.textContent = 'Level five';
              const spacer = document.createElement('div');
              spacer.style.height = '1000px';
              const h6 = document.createElement('h6');
              h6.id = 'test-level-six';
              h6.textContent = 'Level six';
              parent.after(h4, h5, spacer, h6);
            }, { once: true });
            """);
        await NavigateAsync(PostUrl);

        var link = Page.Locator(".post-toc__item[data-level='4'] > .post-toc__sublist > .post-toc__item[data-level='5'] > .post-toc__link");
        await Expect(link).ToHaveAttributeAsync("href", "#test-level-five");
        await Expect(Page.Locator(".post-toc__link[data-heading-id='test-level-six']")).ToHaveCountAsync(0);
        await link.ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("#test-level-five$"));

        await Page.Locator("#test-level-five").EvaluateAsync("""
            heading => {
              window.scrollTo(0, heading.getBoundingClientRect().top + window.scrollY - 80);
              window.dispatchEvent(new Event('scroll'));
            }
            """);
        await Expect(link).ToHaveAttributeAsync("aria-current", "location");
    }

    [TestMethod]
    public async Task MobilensInnehallsforteckningKanOppnasStangasOchStyrasMedTangentbord()
    {
        await Page.SetViewportSizeAsync(393, 851);
        await NavigateAsync(PostUrl);

        var toggle = Page.Locator("[data-post-toc-toggle]");
        var navigation = Page.Locator("#post-toc-navigation");
        var close = Page.Locator("[data-post-toc-close]");

        await Expect(toggle).ToBeVisibleAsync();
        await Expect(navigation).ToBeHiddenAsync();
        await toggle.FocusAsync();
        await Page.Keyboard.PressAsync("Enter");
        await Expect(navigation).ToBeVisibleAsync();
        await Expect(close).ToBeFocusedAsync();

        await Page.Keyboard.PressAsync("Escape");
        await Expect(navigation).ToBeHiddenAsync();
        await Expect(toggle).ToBeFocusedAsync();

        await toggle.FocusAsync();
        await Page.Keyboard.PressAsync("Space");
        await Expect(navigation).ToBeVisibleAsync();
        await close.FocusAsync();
        await Page.Keyboard.PressAsync("Enter");
        await Expect(navigation).ToBeHiddenAsync();
        await Expect(toggle).ToBeFocusedAsync();

        await toggle.FocusAsync();
        await Page.Keyboard.PressAsync("Enter");
        var link = Page.Locator(".post-toc__link").Nth(1);
        var headingId = await link.GetAttributeAsync("data-heading-id");
        Assert.IsNotNull(headingId);
        await link.FocusAsync();
        await Page.Keyboard.PressAsync("Enter");
        await Expect(navigation).ToBeHiddenAsync();
        await Expect(Page).ToHaveURLAsync(new Regex($"#{Regex.Escape(Uri.EscapeDataString(headingId))}$"));
        await Expect(Page.Locator($"[id=\"{headingId}\"]")).ToBeFocusedAsync();
    }
}
