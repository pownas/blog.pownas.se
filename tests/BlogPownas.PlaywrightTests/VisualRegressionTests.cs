namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class VisualRegressionTests : BlogPageTest
{
    private const int MaximumDifferentPixels = 100;
    private const int ColorDifferenceThreshold = 51;

    [TestMethod]
    [DataRow("/", "homepage")]
    [DataRow("/kategori/dotnet/", "kategori-dotnet")]
    [DataRow("/2020/09/01/nyera/", "blogpost-nyera")]
    [DataRow("/2025/01/09/comparing-lists/", "blogpost-comparing-lists")]
    [DataRow("/2026/04/26/dotnet-livscykel-hantering/", "blogpost-lifecycle")]
    [DataRow("/sida/2/", "pagination-page-2")]
    public async Task SidanMatcharBefintligTypescriptReferensbild(string url, string snapshotName)
    {
        var mismatches = new List<string>();
        var viewports = new (string Name, int Width, int Height, float Scale, bool IsMobile, bool HasTouch)[]
        {
            ("desktop", 1280, 720, 1f, false, false),
            ("tablet", 810, 1080, 2f, true, true),
            ("mobile", 393, 851, 2.75f, true, true)
        };

        foreach (var viewport in viewports)
        {
            foreach (var scheme in new[] { ColorScheme.Dark, ColorScheme.Light })
            {
                var schemeName = scheme == ColorScheme.Dark ? "dark" : "light";
                var projectName = $"chromium-{viewport.Name}-{schemeName}";
                var platformName = OperatingSystem.IsWindows()
                    ? "win32"
                    : OperatingSystem.IsLinux()
                        ? "linux"
                        : "darwin";
                var snapshotPath = Path.Combine(
                    BlogTestServer.RepositoryRoot,
                    "tests",
                    "visual-regression.spec.ts-snapshots",
                    $"{snapshotName}-{projectName}-{platformName}.png");
                if (!File.Exists(snapshotPath))
                {
                    throw new FileNotFoundException($"The existing TypeScript screenshot baseline was not found: {snapshotPath}");
                }

                await using var context = await Browser.NewContextAsync(new BrowserNewContextOptions
                {
                    ViewportSize = new() { Width = viewport.Width, Height = viewport.Height },
                    DeviceScaleFactor = viewport.Scale,
                    IsMobile = viewport.IsMobile,
                    HasTouch = viewport.HasTouch,
                    ColorScheme = scheme
                });
                await using var page = await context.NewPageAsync();
                var response = await page.GotoAsync(new Uri(BlogTestServer.BaseUri, url).AbsoluteUri);
                Assert.IsNotNull(response);
                Assert.IsTrue(response.Status < 400, $"{url} returned HTTP {response.Status}.");

                var actualScreenshot = await page.ScreenshotAsync(new PageScreenshotOptions
                {
                    FullPage = true,
                    Animations = ScreenshotAnimations.Disabled,
                    Scale = ScreenshotScale.Css
                });
                var expectedScreenshot = Convert.ToBase64String(await File.ReadAllBytesAsync(snapshotPath));
                var actualScreenshotBase64 = Convert.ToBase64String(actualScreenshot);
                var comparison = await page.EvaluateAsync<int[]>("""
                    async ({ expectedBase64, actualBase64, threshold }) => {
                      const loadImage = source => new Promise((resolve, reject) => {
                        const image = new Image();
                        image.onload = () => resolve(image);
                        image.onerror = reject;
                        image.src = `data:image/png;base64,${source}`;
                      });
                      const [expected, actual] = await Promise.all([
                        loadImage(expectedBase64),
                        loadImage(actualBase64)
                      ]);
                      if (expected.width !== actual.width || expected.height !== actual.height) {
                        return [0, -1, expected.width, expected.height, actual.width, actual.height];
                      }
                      const canvas = document.createElement('canvas');
                      canvas.width = expected.width;
                      canvas.height = expected.height;
                      const context = canvas.getContext('2d');
                      context.drawImage(expected, 0, 0);
                      const expectedPixels = context.getImageData(0, 0, canvas.width, canvas.height).data;
                      context.clearRect(0, 0, canvas.width, canvas.height);
                      context.drawImage(actual, 0, 0);
                      const actualPixels = context.getImageData(0, 0, canvas.width, canvas.height).data;
                      let differentPixels = 0;
                      for (let index = 0; index < expectedPixels.length; index += 4) {
                        const difference = Math.max(
                          Math.abs(expectedPixels[index] - actualPixels[index]),
                          Math.abs(expectedPixels[index + 1] - actualPixels[index + 1]),
                          Math.abs(expectedPixels[index + 2] - actualPixels[index + 2])
                        );
                        if (difference > threshold) differentPixels += 1;
                      }
                      return [1, differentPixels, expected.width, expected.height, actual.width, actual.height];
                    }
                    """, new
                {
                    expectedBase64 = expectedScreenshot,
                    actualBase64 = actualScreenshotBase64,
                    threshold = ColorDifferenceThreshold
                });

                if (comparison[0] != 1)
                {
                    mismatches.Add($"Screenshot dimensions differ for {snapshotPath}: baseline {comparison[2]}x{comparison[3]}, actual {comparison[4]}x{comparison[5]}.");
                    continue;
                }

                if (comparison[1] > MaximumDifferentPixels)
                {
                    mismatches.Add($"{snapshotPath} differs by {comparison[1]} pixels (limit {MaximumDifferentPixels}).");
                }
            }
        }

        Assert.AreEqual(0, mismatches.Count, string.Join(Environment.NewLine, mismatches));
    }
}
