# My Bevel Blog

A blog built with [Bevel](https://github.com/khalidabuhakmeh/bevel): Markdown posts, authors, paging, an RSS feed (Bevel.Feeds) and a sitemap.

```bash
dotnet watch --no-hot-reload  # live pages, rebuild + reload on every edit (drafts are visible)
dotnet run -c Release -- --bevel-build        # publish export: static HTML, rss.xml and sitemap.xml into wwwroot/
```

Always export with `-c Release` (or `dotnet publish -p:BevelExportOnPublish=true`). A Debug build runs build-time code as
`Development`, and the `DropDrafts` processor keeps drafts there, so `dotnet run -- --bevel-build` would publish them.

The export goes into `wwwroot/` (git-ignored; `wwwroot/css/` is kept). Deploy that folder to any static host.

- Posts: `Data/Posts/*.md`, or `Data/Posts/<slug>/index.md` with images beside it. `draft: true` keeps a post out of Release exports (drafts show in `dotnet watch` and Debug builds).
- Site settings: `Data/Site/site.yaml`. Keep the title YAML-safe. Set `BevelOptions.SiteUrl` (your site origin, no path) in `Program.cs`; the feed and sitemap need it.
- Authors: `Data/Authors/authors.json`.
- Starter content: created with `--no-sample-content`, only `Data/Posts/welcome.md` is included; otherwise the sample posts (`hello-world.md`, a folder post with an image, and a draft) are, and `welcome.md` is not.
- Hosting under a sub-path (e.g. GitHub project pages)? Create the project with `--base-path /repo`.

More in the [Bevel docs](https://khalidabuhakmeh.github.io/bevel/).
