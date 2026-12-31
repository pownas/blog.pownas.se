namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class MermaidTests : BlogPageTest
{
    [TestMethod]
    public async Task MermaidDiagramRenderasOchVanligaKodblockBevaras()
    {
        await NavigateAsync("/alla-inlagg/");
        await Expect(Page.Locator("script[src*='mermaid.min.js']")).ToHaveCountAsync(0);

        await NavigateAsync("/2026/06/16/open-telemetry/");

        await Expect(Page.Locator(".post-content .mermaid-diagram svg")).ToHaveCountAsync(2);
        await Expect(Page.Locator("script[src*='mermaid.min.js']")).ToHaveCountAsync(1);
        await Expect(Page.Locator(".post-content pre > code.language-mermaid")).ToHaveCountAsync(0);
        await Expect(Page.Locator(".post-content pre > code.language-csharp").First).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task EngelskaC4DiagramRenderasEfterOversattning()
    {
        await NavigateAsync("/en/2026/07/14/create-a-shared-system-landscape-with-c4/");

        await Expect(Page.Locator(".post-content .mermaid-diagram svg").First).ToBeVisibleAsync();
        await Expect(Page.Locator(".post-content pre[data-mermaid-failed='true']")).ToHaveCountAsync(0);
    }

    [TestMethod]
    public async Task OgiltigMermaidSyntaxVisarDetUrsprungligaKodblocket()
    {
        await NavigateAsync("/2026/06/16/open-telemetry/");

        await Page.EvaluateAsync<bool>("""
            async () => {
              const postContent = document.querySelector('.post-content');
              if (!postContent || typeof window.renderMermaidDiagrams !== 'function') {
                throw new Error('Mermaid rendering helpers are not available.');
              }
              const pre = document.createElement('pre');
              const code = document.createElement('code');
              code.className = 'language-mermaid';
              code.textContent = 'graph TD\\n  A-->\\n';
              pre.appendChild(code);
              postContent.appendChild(pre);
              await window.renderMermaidDiagrams();
              return true;
            }
            """);

        var fallbackCodeBlock = Page.Locator(".post-content pre[data-mermaid-failed='true'] code.language-mermaid").Last;
        await Expect(fallbackCodeBlock).ToContainTextAsync("graph TD");
        await Expect(Page.Locator(".post-content .mermaid-error").Last).ToBeVisibleAsync();
    }
}
