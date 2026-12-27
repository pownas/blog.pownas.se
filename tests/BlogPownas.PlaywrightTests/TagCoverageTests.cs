using System.Text.Json;
using System.Text.RegularExpressions;
using System.Globalization;

namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class TagCoverageTests : BlogPageTest
{
    private static readonly JsonSerializerOptions TagDefinitionJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    [TestMethod]
    public async Task TaggarVisasIBokstavsordningPaStartsidanOchIMenyn()
    {
        await NavigateAsync("/");

        var homepageTags = (await Page.Locator(".tags-list .tag-link").AllTextContentsAsync()).ToArray();
        var expectedOrder = homepageTags.Order(StringComparer.Create(CultureInfo.GetCultureInfo("sv-SE"), true)).ToArray();
        CollectionAssert.AreEqual(expectedOrder, homepageTags);
        CollectionAssert.AreEqual(homepageTags,
            (await Page.Locator(".dropdown-content--grid a").AllTextContentsAsync()).ToArray());
    }

    [TestMethod]
    public async Task PostTaggarFinnsIJsonOchTaggsidanSvarar()
    {
        var postsDirectory = Path.Combine(BlogTestServer.RepositoryRoot, "BlogPownas", "Data", "Posts");
        var definitionsPath = Path.Combine(BlogTestServer.RepositoryRoot, "BlogPownas", "Data", "Tags", "tags.json");
        var definitions = JsonSerializer.Deserialize<TagDefinition[]>(File.ReadAllText(definitionsPath), TagDefinitionJsonOptions)
            ?? throw new InvalidDataException("The tag definitions JSON is empty or invalid.");
        var definedTags = definitions.Select(definition => definition.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var referencedTags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var postFile in Directory.EnumerateFiles(postsDirectory, "*.md"))
        {
            var content = File.ReadAllText(postFile);
            var match = Regex.Match(content, @"(?m)^tags:\s*(\[[^\r\n]*\])\s*$");
            if (!match.Success)
            {
                continue;
            }

            var tags = JsonSerializer.Deserialize<string[]>(match.Groups[1].Value)
                ?? throw new InvalidDataException($"The tags array in {Path.GetFileName(postFile)} is invalid.");
            referencedTags.UnionWith(tags);
        }

        var missingTags = referencedTags.Where(tag => !definedTags.Contains(tag)).Order(StringComparer.OrdinalIgnoreCase).ToArray();
        Assert.AreEqual(0, missingTags.Length, $"Tags without definitions: {string.Join(", ", missingTags)}");

        var unusedTags = definedTags.Where(tag => !referencedTags.Contains(tag)).Order(StringComparer.OrdinalIgnoreCase).ToArray();
        Assert.AreEqual(0, unusedTags.Length, $"Unused tag definitions: {string.Join(", ", unusedTags)}");

        var response = await NavigateAsync("/tag/dotnet/");
        Assert.IsNotNull(response);
        Assert.IsTrue(response.Status < 400, $"The /tag/dotnet/ page returned HTTP {response.Status}.");
        await Expect(Page.Locator(".tag-page > .page-heading")).ToHaveTextAsync(".NET");
        await Expect(Page.Locator(".tag-page > .tag-description")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task GammalKategorilankFungerarSomTaggsida()
    {
        var response = await NavigateAsync("/kategori/dotnet/");

        Assert.IsNotNull(response);
        Assert.IsTrue(response.Status < 400, $"The legacy /kategori/dotnet/ route returned HTTP {response.Status}.");
        await Expect(Page.Locator(".tag-page > .page-heading")).ToHaveTextAsync(".NET");
        await Expect(Page.Locator("link[rel='canonical']")).ToHaveAttributeAsync(
            "href",
            new Regex("/tag/dotnet/$"));
    }

    private sealed record TagDefinition(string Name, string Title, string Description);
}
