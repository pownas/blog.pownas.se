namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class CrawlerTests : BlogPageTest
{
    [TestMethod]
    public async Task AllaInternaLankarKanCrawlasUtanFelstatus()
    {
        var baseUri = BlogTestServer.BaseUri;
        var pending = new Queue<Uri>();
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        pending.Enqueue(baseUri);

        while (pending.TryDequeue(out var url))
        {
            var normalizedUrl = WithoutFragment(url);
            if (!visited.Add(normalizedUrl.AbsoluteUri))
            {
                continue;
            }

            var response = await Page.GotoAsync(normalizedUrl.AbsoluteUri, new PageGotoOptions
            {
                WaitUntil = WaitUntilState.DOMContentLoaded
            });
            if (response is null)
            {
                throw new AssertFailedException($"No response was received for {normalizedUrl}.");
            }

            Assert.IsTrue(response.Status < 400, $"{normalizedUrl} returned HTTP {response.Status}.");

            var links = await Page.Locator("a[href]").EvaluateAllAsync<string[]>("anchors => anchors.map(anchor => anchor.href)");
            foreach (var link in links)
            {
                if (!Uri.TryCreate(link, UriKind.Absolute, out var target) ||
                    !string.Equals(target.Scheme, baseUri.Scheme, StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(target.Authority, baseUri.Authority, StringComparison.OrdinalIgnoreCase) ||
                    !baseUri.IsBaseOf(target))
                {
                    continue;
                }

                var normalizedTarget = WithoutFragment(target);
                if (!visited.Contains(normalizedTarget.AbsoluteUri))
                {
                    pending.Enqueue(normalizedTarget);
                }
            }
        }
    }

    private static Uri WithoutFragment(Uri uri) => new UriBuilder(uri) { Fragment = string.Empty }.Uri;
}
