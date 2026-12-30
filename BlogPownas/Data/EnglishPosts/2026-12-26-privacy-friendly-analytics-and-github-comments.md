---
title: "Cookie-Free Analytics and Comments via GitHub – How I Upgraded the Blog"
date: 2026-12-26
translationId: 2026-12-26-statistik-och-kommentarer
tags: ["github-pages", "cloudflare", "giscus", "webbstatistik", "blogg"]
description: "How I connected my static blog to Cloudflare Web Analytics for privacy-friendly statistics and Giscus for comments via GitHub Discussions."
---

# Cookie-Free Analytics and Comments via GitHub

When you run a static blog on GitHub Pages, there is no database or backend of your own to count page views or save comments. At the same time, I wanted to avoid heavy third-party solutions that require annoying cookie banners or track visitors unnecessarily.

<!--more-->

The solution was a combination of two free services that are perfect for static sites: **Cloudflare Web Analytics** for web analytics and **Giscus** for comments. Here's a brief overview of how I set them up and one small pitfall to watch out for.

*(You can see the actual code changes here: [Commits on GitHub](https://github.com/pownas/blog.pownas.se/commits/main/))*

---

## 1. Privacy-friendly analytics with Cloudflare Web Analytics

The goal for the analytics was simple: I don't need a public visitor counter on the blog posts themselves, just a private view where I can see which posts are read, where the traffic comes from, and how often the blog is visited.

That's why I chose **Cloudflare Web Analytics**:

* **Completely free**—and you don't even need to move your domain or DNS to Cloudflare.
* **No cookies**—no tracking of personal information, so no cookie banner is needed.
* **Easy to install**—just a small `<script>` block added to the global HTML template (before `</body>`), so all pages and new posts are tracked automatically.

The data then appears directly in Cloudflare's interface, broken down by URL, without slowing down the site or annoying readers.

---

## 2. Comments without a database with Giscus

I also wanted to add a comment section to make the blog a little more lively. **Giscus** is a convenient choice for developer blogs because it uses **GitHub Discussions** behind the scenes. That means:

* All comments are safely stored in my own GitHub repository.
* No extra accounts or databases are needed.
* The comment section is embedded in blog posts through an `<iframe>`.

### The pitfall: "giscus.app refused to connect"

When I tested the comment section on the real domain, I initially encountered the classic **"giscus.app refused to connect"** error (equivalent to *Refused to connect* / CSP `frame-ancestors`).

The cause was that I was using a `giscus.json` file in the root of the repository to control the settings, and then Giscus automatically blocks all domains that aren't explicitly listed.

The fix was to make sure the exact domain (with `https://` and without a trailing slash) is listed under `origins`, and to add `originsRegex` so local development on `localhost` continues to work:

```json
{
  "origins": [
	"https://blog.pownas.se",
	"https://pownas.se"
  ],
  "originsRegex": [
	"http://localhost:[0-9]+"
  ]
}
```

After pushing to GitHub and waiting a minute or so, the comment section appeared exactly as it should.

---

## The result

With just a few lines of configuration and a small script, the blog now has both web analytics and a working comment section—without cookies, heavy dependencies, or our own servers. The site stays as fast and easy to maintain as before, while I get a better understanding of what people actually read and visitors have a simple way to get in touch.

```