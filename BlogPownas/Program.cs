using Bevel.Feeds;
using BlogPownas;
using BlogPownas.Data;
using BlogPownas.Pages;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSiteMarkdown();
builder.Services.AddHttpContextAccessor();
var paginationSettings = new PaginationSettings(
    builder.Configuration.GetValue<int?>("Pagination:PageSize")
        ?? throw new InvalidOperationException("Pagination:PageSize must be configured."),
    builder.Configuration.GetValue<int?>("Pagination:MaximumVisiblePageNumbers")
        ?? throw new InvalidOperationException("Pagination:MaximumVisiblePageNumbers must be configured."),
    builder.Configuration.GetValue<int?>("Pagination:MobilePageNumberRadius")
        ?? throw new InvalidOperationException("Pagination:MobilePageNumberRadius must be configured."));
builder.Services.AddSingleton(paginationSettings);
var rssFeedMaxItems = builder.Configuration.GetValue<int?>("RssFeed:MaxItems")
    ?? throw new InvalidOperationException("RssFeed:MaxItems must be configured.");
if (rssFeedMaxItems < 1)
    throw new InvalidOperationException("RssFeed:MaxItems must be at least 1.");

var pathBase = Environment.GetEnvironmentVariable("BEVEL_PATH_BASE") ?? "";
builder.AddBevel(options =>
{
    options.PathBase = pathBase;
    options.SiteUrl = Environment.GetEnvironmentVariable("BEVEL_SITE_URL") ?? "https://blog.pownas.se";
    options.OutputStyle = BevelOutputStyle.DirectoryIndex;
});

var app = builder.Build();

if (pathBase.Length > 0)
{
    app.UsePathBase(pathBase);
}

app.UseStatusCodePagesWithReExecute("/404.html");
app.MapStaticAssets();

app.MapStaticPaged<HomePage>("/sida/{PageNumber}", (ISiteData data) => data.Posts,
    pageSize: paginationSettings.PageSize, mapFirstPageAtRoot: true);
app.MapStatic<AllPostsPage>("/alla-inlagg");
app.MapStatic<EnglishHomePage>("/en");
app.MapStatic<EnglishAllPostsPage>("/en/all-posts");
app.MapStatic<EnglishTagPage>("/en/tag/{EnglishSlug}", (ISiteData data) => data.TagDefinitions);
app.MapStatic<NotFoundPage>("/404.html");
app.MapStatic<PostPage>("/{Year}/{Month}/{Day}/{UrlSlug}", (ISiteData data) => data.Posts);
app.MapStatic<EnglishPostPage>("/en/{Year}/{Month}/{Day}/{UrlSlug}", (ISiteData data) => data.EnglishPosts);
app.MapStatic<TagPage>("/tag/{Slug}", (ISiteData data) => data.Posts.Tags);
app.MapStatic<TagPage>("/kategori/{Slug}", (ISiteData data) => data.Posts.Tags);

app.MapRssFeed("/feed.xml", sp =>
{
    var data = sp.GetRequiredService<ISiteData>();
    var links = sp.GetRequiredService<ISiteLinks>();
    return new BevelFeed(data.Site.Title, data.Posts
        .Select(p => new BevelFeedItem(
            links.Asset($"/{p.Year}/{p.Month:00}/{p.Day:00}/{p.UrlSlug}/"), p.Title)
        {
            Summary = string.IsNullOrWhiteSpace(p.Summary) ? p.Excerpt : p.Summary,
            Published = p.Date
        }))
    {
        Description = data.Site.Description,
        MaxItems = rssFeedMaxItems
    };
});
app.MapRssFeed("/en/feed.xml", sp =>
{
    var data = sp.GetRequiredService<ISiteData>();
    var links = sp.GetRequiredService<ISiteLinks>();
    return new BevelFeed(data.Site.EnglishTitle, data.EnglishPosts
        .Select(post => new BevelFeedItem(
            links.Asset($"/en/{post.Year}/{post.Month}/{post.Day}/{post.UrlSlug}/"), post.Title)
        {
            Summary = string.IsNullOrWhiteSpace(post.Summary) ? post.Excerpt : post.Summary,
            Published = post.Date
        }))
    {
        Description = data.Site.EnglishDescription,
        MaxItems = rssFeedMaxItems
    };
});

app.MapSitemap();

app.Run();
