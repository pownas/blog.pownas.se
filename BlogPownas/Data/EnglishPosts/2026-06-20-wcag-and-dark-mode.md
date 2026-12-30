---
title: 'Dark mode: Not a legal requirement, but important for your users (how to implement it)'
date: '2026-06-20T22:52:00+02:00'
translationId: 2026-06-20-wcag-och-dark-mode
tags: ["webbutveckling", "css", "programmering"]
---

"Do we really have to build a dark mode to meet accessibility requirements?" This is one of the most common questions when organizations adapt their digital services to the DOS Act and the European Accessibility Act. The answer is both simpler and more complex than you might think. Let's sort out the law, the medical science, and how to build a robust technical architecture.

<!--more-->
---

## 1. Myth-busting: Is dark mode a legal requirement?

Let's rip off the Band-Aid: **No, unfortunately, it is not yet a legal requirement to offer both a light and a dark mode.**

The European standard for digital accessibility, [EN 301 549 V3.2.1](https://www.etsi.org/deliver/etsi_en/301500_301599/301549/03.02.01_60/en_301549v030201p.pdf) (on which Swedish legislation is based), follows the [WCAG 2.1](https://www.w3.org/TR/WCAG21/) guidelines at level AA. Neither the EN standard nor WCAG defines the term "dark mode," and there are no success criteria that require a switch between light and dark themes.

### What the law actually requires

What you *are* legally required to meet, however, is contrast and adaptability:

* **Contrast (WCAG 1.4.3 & 1.4.11):** Regardless of whether your application is black, white, or neon pink, text must have a contrast ratio of at least 4.5:1 against its background (3:1 for large text and UI components).
* **Respect system settings:** Your website or app must not break if a user enforces their own colors through their operating system, for example by using Windows High Contrast mode.

So you are not breaking the law if you build only a light-themed website—as long as the colors have the correct contrast.

---

## 2. Why you should still build it (good practice)

Even though the law doesn't require it, dark mode is now considered an industry standard and very good practice. The reasons go far beyond trends and aesthetics.

### The medical and cognitive aspects

For many users, dark mode is the difference between being able to use a service and being forced to close it.

* **Photophobia and migraines:** For people with extreme light sensitivity or migraines, a large white screen can feel like staring into a flashlight.
* **Cataracts:** Reduces glare, which helps people with clouding of the eye's lens.
* **Astigmatism and the importance of choice:** For people with astigmatism, dark mode can actually make reading *harder* due to a "halation effect" (a blurry halo around white text on a black background). That's precisely why this is about offering a **choice**—never force the user into either light or dark mode.

### Platform standards and WCAG AAA

Apple, Google, and W3C all encourage developers to respect the user's system preference. In addition, if your organization is aiming for the highest possible level of accessibility (WCAG Level AAA), there is criterion *1.4.8 Visual Presentation*, which requires users to be able to set foreground and background colors themselves. Dark mode support is an industry-standard step in that direction.

---

## 3. Technical architecture: How to build it right

How do we build this so it scales, whether it's a website, a Blazor application, or a native app? The secret is **Design Tokens** and semantic decoupling.

### Step 1: Design Tokens in CSS

For web and Blazor, build a three-layer architecture using CSS variables (Custom Properties):

**1. Primitive colors:** What the color *is*.

```css
:root {
	--gray-100: #f8f9fa;
	--gray-900: #212529;
	--brand-blue: #0d6efd;
}

```

**2. Semantic colors:** What the color *does* (this is where the magic happens). We use `@media (prefers-color-scheme: dark)` to listen to the system, and `data-theme` for manual overrides.

```css
/* Ljust läge (Standard) */
:root, [data-theme="light"] {
	--bg-primary: var(--gray-100);
	--text-primary: var(--gray-900);
}

/* Mörkt läge */
@media (prefers-color-scheme: dark) {
	:root:not([data-theme="light"]) {
		--bg-primary: var(--gray-900);
		--text-primary: var(--gray-100);
	}
}

```

**3. The component layer:** Your UI components now refer *only* to the semantic layer.

```css
.card {
	background-color: var(--bg-primary);
	color: var(--text-primary);
}

```

### Step 2: Native apps (iOS & Android)

When building native apps, you can often avoid writing your own variables from scratch, because operating systems have this built in:

* **.NET MAUI:** Use `AppThemeBinding` in XAML to switch colors automatically.
* **iOS (SwiftUI):** Use Asset Catalogs to set a "Dark Appearance" for your colors, or use Apple's built-in semantic colors such as `.systemBackground`.
* **Android (Jetpack Compose):** Create a `MaterialTheme` that dynamically switches the color palette based on the `isSystemInDarkTheme()` function.

### Step 3: Decouple the logic (example for .NET/Blazor)

To let the user change the theme manually without cluttering your components with JavaScript calls, it's elegant to use *Dependency Injection*.

Create an `IThemeService` that handles communication with `localStorage` and sets the right `data-theme` attribute on the HTML document. By running a minimal inline script in your `<head>` that reads `localStorage` immediately, you also avoid the dreaded "FOUC" (Flash of Unstyled Content) before Blazor has had a chance to load.

---

## Summary

Building dark mode support isn't about ticking off a legal requirement in the DOS Act. It's about the principles of **Universal Design**—creating an interface with built-in flexibility that recognizes that people have different cognitive and visual needs.

By using Design Tokens and respecting `prefers-color-scheme`, you future-proof your codebase, make your designers happy, and, above all, create a much friendlier experience for your end users.

---

## Sources and further reading

### Laws, directives, and standards

* **Digg (Swedish Agency for Digital Government):** [Guidance for web development and the DOS Act](https://www.digg.se). This contains Sweden's official interpretations of the Act on Accessibility to Digital Public Services and how to meet the requirements in practice.
* **ETSI - EN 301 549 V3.2.1:** [Accessibility requirements for ICT products and services](https://www.etsi.org/deliver/etsi_en/301500_301599/301549/03.02.01_60/en_301549v030201p.pdf). The official standards document that forms the legal basis for accessibility requirements in Europe.

### WCAG and web accessibility

* **W3C (World Wide Web Consortium):** [WCAG 2.1 Standard](https://www.w3.org/TR/WCAG21/). The full guidelines for accessible web content.
* *Specifically for contrast:* Read more under success criteria [1.4.3 Contrast (Minimum)](https://www.w3.org/WAI/WCAG21/Understanding/contrast-minimum.html) and [1.4.11 Non-text Contrast](https://www.w3.org/WAI/WCAG21/Understanding/non-text-contrast.html).
* *Specifically for visual adaptation:* Read more under the Level AAA criterion [1.4.8 Visual Presentation](https://www.w3.org/WAI/WCAG21/Understanding/visual-presentation.html).

### Cognitive and medical aspects

* **W3C Web Accessibility Initiative (WAI):** [Cognitive Accessibility Guidance](https://www.w3.org/WAI/cognitive/). Resources and research from the cognitive accessibility task force on how flexible interfaces help people with different needs.
* **The A11y Project:** [a11yproject.com](https://www.a11yproject.com/). A fantastic community-driven initiative that gathers patterns, checklists, and articles about digital accessibility.
* **Research on Dark Mode & Astigmatism:** One of the most in-depth and frequently cited articles (covering both technical implementation and medical aspects such as astigmatism and the "halation" effect) is written by Thomas Steiner at Google/Web.dev: [Hello darkness, my old friend](https://web.dev/articles/prefers-color-scheme).
* **Nielsen Norman Group:** [Dark Mode vs. Light Mode: Which Is Better?](https://www.nngroup.com/articles/dark-mode/). A strong source based on usability testing and cognitive research into when light versus dark mode works best for readability.
* Also search for articles about *"Astigmatism and Dark Mode halation effect"* or *"Photophobia web accessibility"* for a medical and accessibility-focused deep dive into why dark mode should always be a choice (opt-in/opt-out) rather than a forced mode.


### Technical documentation and platform guidelines

* **MDN Web Docs (Mozilla):** [CSS @media(prefers-color-scheme)](https://developer.mozilla.org/en-US/docs/Web/CSS/@media/prefers-color-scheme). An excellent technical reference for implementing the CSS media rule on the web.
* **Apple Human Interface Guidelines:** [Dark Mode](https://developer.apple.com/design/human-interface-guidelines/dark-mode). Apple's official recommendations on how and why dark mode should be designed and implemented in iOS apps.
* **Google Material Design 3:** [Dark theme](https://www.google.com/search?q=https://m3.material.io/styles/color/advanced/dark-theme). Google's comprehensive guide to adapting color palettes for Android and the web.
* **Microsoft Learn (.NET MAUI):** [Respond to system theme changes in .NET MAUI](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/system-theme-changes). The official guide to implementing and using `AppThemeBinding` to adapt the app automatically to iOS and Android system settings.
* **Microsoft Learn (Blazor):** [ASP.NET Core Blazor CSS isolation](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/css-isolation). Microsoft's documentation on how to structure CSS per component, which is an excellent foundation when setting up Design Tokens for different themes.
