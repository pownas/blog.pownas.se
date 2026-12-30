namespace BlogPownas.Data;

public static class WebPageTranslation
{
    public static string GoogleTranslateEnglish(string blogBaseUrl, string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(blogBaseUrl);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var canonicalPath = path.StartsWith("/", StringComparison.Ordinal) ? path : $"/{path}";
        if (!canonicalPath.EndsWith("/", StringComparison.Ordinal))
            canonicalPath += "/";

        var sourceUrl = blogBaseUrl.TrimEnd('/') + canonicalPath;
        return $"https://translate.google.com/translate?sl=sv&tl=en&u={Uri.EscapeDataString(sourceUrl)}";
    }
}
