using Bevel.Feeds;
using BlogPownas;
using BlogPownas.Data;
using BlogPownas.Pages;
using BlogPownas.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSiteMarkdown();
builder.Services.AddHttpContextAccessor();
var blogSettings = builder.Configuration.GetSection(BlogSettings.SectionName).Get<BlogSettings>()
    ?? throw new InvalidOperationException($"{BlogSettings.SectionName} configuration is required.");
blogSettings.Validate();
var giscusSettings = builder.Configuration.GetSection(GiscusSettings.SectionName).Get<GiscusSettings>() ?? new();
giscusSettings.Validate();
builder.Services.AddSingleton(blogSettings);
builder.Services.AddSingleton(giscusSettings);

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
    pageSize: blogSettings.Pagination.PageSize, mapFirstPageAtRoot: true);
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
        MaxItems = blogSettings.RssFeed.MaxItems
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
        MaxItems = blogSettings.RssFeed.MaxItems
    };
});

app.MapSitemap();

app.Run();
