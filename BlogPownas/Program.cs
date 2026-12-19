using Bevel.Feeds;
using BlogPownas;
using BlogPownas.Data;
using BlogPownas.Pages;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSiteMarkdown();

builder.AddBevel(options =>
{
    // The site ORIGIN only (no path). Feeds, the sitemap and og:image need absolute URLs. A sub-path belongs in
    // PathBase below, which links.To / links.Asset add for you, so putting it here would double it.
    options.SiteUrl = "https://example.com";
    options.OutputStyle = BevelOutputStyle.DirectoryIndex;
    // Images next to posts: Data/Posts/<slug>/diagram.svg is served and exported at /posts/<slug>/diagram.svg.
    // Only these patterns are published, so index.md is never served.
    options.AssetFolders.Add(new("Data/Posts", "/posts", "*.png", "*.jpg", "*.svg", "*.webp"));
});

var app = builder.Build();

app.UseStaticFiles();

// Unknown URLs render the Bevel /404.html page and keep the 404 status.
app.UseStatusCodePagesWithReExecute("/404.html");

// Home is a paged collection: page 1 is served at "/", the rest at /page/{PageNumber}.
app.MapStaticPaged<HomePage>("/page/{PageNumber}", (ISiteData data) => data.Posts,
    pageSize: 5, mapFirstPageAtRoot: true);
app.MapStatic<AboutPage>("/about");
app.MapStatic<NotFoundPage>("/404.html");

// One page per post. The item type comes from the delegate's return type and flows into the page's typed [Parameter];
// route tokens bind to item properties.
app.MapStatic<PostPage>("/posts/{Slug}", (ISiteData data) => data.Posts);

// RSS feed (Bevel.Feeds). You own the filtering and ordering; absolute URLs come from SiteUrl + PathBase.
app.MapRssFeed("/rss.xml", sp =>
{
    var data = sp.GetRequiredService<ISiteData>();
    var links = sp.GetRequiredService<ISiteLinks>();
    return new BevelFeed(data.Site.Title, data.Posts.OrderByDescending(p => p.Date)
        .Select(p => new BevelFeedItem(links.To(p), p.Title)
        {
            Summary = string.IsNullOrWhiteSpace(p.Summary) ? p.Excerpt : p.Summary,
            Published = new DateTimeOffset(p.Date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero)
        }))
    {
        Description = data.Site.Description,
        MaxItems = 20
    };
});

// Sitemap of every exported page (core Bevel; the feed is never listed).
app.MapSitemap();

app.Run();
