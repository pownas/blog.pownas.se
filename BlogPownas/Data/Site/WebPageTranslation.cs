namespace BlogPownas.Data;

public static class WebPageTranslation
{
    public static string GoogleTranslateEnglish(string blogBaseUrl, string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(blogBaseUrl);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var canonicalPath = path.StartsWith('/') ? path : $"/{path}";
        if (!canonicalPath.EndsWith('/'))
            canonicalPath += "/";

        var sourceUrl = blogBaseUrl.TrimEnd('/') + canonicalPath;
        return $"https://translate.google.com/translate?sl=sv&tl=en&u={Uri.EscapeDataString(sourceUrl)}";
    }
}
