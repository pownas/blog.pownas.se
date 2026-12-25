using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace BlogPownas.PlaywrightTests;

[TestClass]
public sealed class BlogTestServer
{
    private static readonly ConcurrentQueue<string> Output = new();
    private static Process? serverProcess;

    public static Uri BaseUri { get; private set; } = new("http://127.0.0.1/");

    public static string RepositoryRoot { get; private set; } = string.Empty;

    [AssemblyInitialize]
    public static async Task StartAsync(TestContext _)
    {
        RepositoryRoot = FindRepositoryRoot();
        var configuredBaseUrl = Environment.GetEnvironmentVariable("BLOG_BASE_URL");
        if (!string.IsNullOrWhiteSpace(configuredBaseUrl))
        {
            BaseUri = NormalizeBaseUri(configuredBaseUrl);
            return;
        }

        var port = GetAvailablePort();
        BaseUri = new Uri($"http://127.0.0.1:{port}/");
        var startInfo = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = RepositoryRoot,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        startInfo.ArgumentList.Add("run");
        startInfo.ArgumentList.Add("--no-launch-profile");
        startInfo.ArgumentList.Add("--no-build");
        startInfo.ArgumentList.Add("--configuration");
        startInfo.ArgumentList.Add(new DirectoryInfo(AppContext.BaseDirectory).Parent?.Name ?? "Debug");
        startInfo.ArgumentList.Add("--project");
        startInfo.ArgumentList.Add(Path.Combine(RepositoryRoot, "BlogPownas", "BlogPownas.csproj"));
        startInfo.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        startInfo.Environment["ASPNETCORE_URLS"] = BaseUri.GetLeftPart(UriPartial.Authority);
        startInfo.Environment["BEVEL_PATH_BASE"] = string.Empty;
        startInfo.Environment["BEVEL_SITE_URL"] = "https://blog.pownas.se";
        startInfo.Environment["CLOUDFLARE_TOKEN"] = "local-test-token";

        serverProcess = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Could not start the local blog application.");
        serverProcess.OutputDataReceived += (_, args) => EnqueueOutput(args.Data);
        serverProcess.ErrorDataReceived += (_, args) => EnqueueOutput(args.Data);
        serverProcess.BeginOutputReadLine();
        serverProcess.BeginErrorReadLine();

        await WaitForServerAsync();
    }

    [AssemblyCleanup]
    public static async Task StopAsync()
    {
        if (serverProcess is { HasExited: false })
        {
            serverProcess.Kill(entireProcessTree: true);
            await serverProcess.WaitForExitAsync();
        }

        serverProcess?.Dispose();
    }

    private static async Task WaitForServerAsync()
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
        var deadline = DateTime.UtcNow.AddMinutes(2);

        while (DateTime.UtcNow < deadline)
        {
            if (serverProcess is { HasExited: true })
            {
                throw new InvalidOperationException(
                    $"The local blog application exited before becoming ready.{Environment.NewLine}{GetRecentOutput()}");
            }

            try
            {
                using var response = await client.GetAsync(BaseUri);
                if (response.IsSuccessStatusCode)
                {
                    return;
                }
            }
            catch (HttpRequestException)
            {
            }
            catch (TaskCanceledException)
            {
            }

            await Task.Delay(250);
        }

        throw new TimeoutException(
            $"The local blog application did not become ready at {BaseUri}.{Environment.NewLine}{GetRecentOutput()}");
    }

    private static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "BlogPownas", "BlogPownas.csproj")))
            {
                return directory.FullName;
            }
        }

        throw new DirectoryNotFoundException("Could not locate the BlogPownas production project from the test output directory.");
    }

    private static int GetAvailablePort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }

    private static Uri NormalizeBaseUri(string value)
    {
        var uri = new Uri(value, UriKind.Absolute);
        if (uri.Scheme is not ("http" or "https"))
        {
            throw new ArgumentException("BLOG_BASE_URL must use HTTP or HTTPS.", nameof(value));
        }

        return new Uri(uri.AbsoluteUri.TrimEnd('/') + "/");
    }

    private static void EnqueueOutput(string? line)
    {
        if (line is not null)
        {
            Output.Enqueue(line);
        }
    }

    private static string GetRecentOutput() => string.Join(Environment.NewLine, Output.ToArray().TakeLast(30));
}

public abstract class BlogPageTest : PageTest
{
    protected Task<IResponse?> NavigateAsync(string path) =>
        Page.GotoAsync(new Uri(BlogTestServer.BaseUri, path).AbsoluteUri);
}
