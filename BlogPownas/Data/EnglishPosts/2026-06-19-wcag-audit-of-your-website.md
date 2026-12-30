---
title: 'Accessibility for everyone: How to audit your website against WCAG 2.1'
date: '2026-06-19T21:47:00+02:00'
translationId: 2026-06-19-wcag-granskning-av-din-webbplats
tags: ["webbutveckling", "wcag", "html", "programmering"]
---

Whether the platform you're building is a complex .NET solution, an interactive web-based game, or an inviting information site for the local dance club, there is one common denominator that must never be ignored: **accessibility**.

Auditing a website against WCAG 2.1 (Web Content Accessibility Guidelines) isn't just about ticking off legal requirements; it's about ensuring that your code and design work for all users, regardless of disability. Here are the most important technical and design aspects to focus on during an audit.

<!--more-->

---

## 1. Navigation and operability (keyboard focus)

One of the most critical tests is to put the mouse aside. Can the entire website, including menus, forms, and modal windows, be navigated using only the keyboard (Tab, Enter, Space, arrow keys)?

* **Visible focus:** There must be a clear visual indicator (`:focus`) showing which element is active.
* **No keyboard traps:** The user must never get stuck in a component (such as a popup) without being able to exit it with the keyboard (usually via the Esc key).
* **Skip content:** There should be a "Skip to main content" link for screen reader and keyboard users, so they don't have to tab through the main menu on every page load.

## 2. Contrast and visual presentation

WCAG 2.1 placed extra emphasis on how we present information, especially on mobile devices and for people with low vision.

* **Text contrast:** Normal text must have a contrast ratio of at least 4.5:1 against its background (3:1 for large text).
* **Contrast for interface components:** (New in 2.1) Icons, buttons, input fields, and charts must also have a contrast ratio of at least 3:1 against adjacent colors.
* **Responsiveness (Reflow):** (New in 2.1) Users should be able to zoom in to 400% on a screen (equivalent to 320 CSS pixels wide) without having to scroll in two dimensions. The layout must reflow correctly.

## 3. Semantics and code quality (robustness)

Your HTML must be logically structured so that assistive technologies, such as screen readers, can interpret the page correctly.

* **Heading structure:** Use `<h1>` through `<h6>` in a logical order. Headings form the page's skeleton.
* **Alternative text (alt attributes):** All informative images must have descriptive `alt` text. Purely decorative images should have an empty attribute (`alt=""`).
* **ARIA attributes:** If you build custom interactive components, you must use WAI-ARIA to communicate state (e.g. `aria-expanded="true"`) to screen readers.

## 4. Interaction and error handling

When a user fills in forms or interacts with the system, the interface must be forgiving and clear.

* **Error messages:** If an error occurs (for example, an incorrectly completed field), the error must be described in text, and the system should suggest how to fix it. Color alone must never be the only way to communicate an error.
* **Labels:** All input fields must be associated with a clear `<label>`.

## Summary: Tools for auditing

A successful audit combines automated tools (such as Lighthouse or axe DevTools) with manual testing (keyboard navigation and screen readers such as NVDA or VoiceOver). Automated tools catch syntax errors and obvious contrast problems, but only human testing can determine whether the flow is actually logical.

---

## Sources and further reading

To learn more about the guidelines and find tools for your own audit, the following official sources are recommended:

* **W3C (World Wide Web Consortium):** The official specification for WCAG 2.1. Here you'll find the exact technical requirements and success criteria.
* *Link:* [Web Content Accessibility Guidelines (WCAG) 2.1](https://www.w3.org/TR/WCAG21/)


* **DIGG (Swedish Agency for Digital Government):** Swedish guidance on how to develop websites in accordance with the legal requirements (the DOS Act), providing an excellent practical interpretation of WCAG for Swedish conditions.
* *Link:* [Guidance for web development (webbriktlinjer.se)](https://webbriktlinjer.se/)


* **WebAIM (Web Accessibility In Mind):** One of the best resources for understanding WCAG in practice. They offer excellent guides, checklists, and the industry-standard contrast measurement tool.
* *Link:* [WebAIM's WCAG 2 Checklist](https://webaim.org/standards/wcag/checklist)
* *Tool:* [WebAIM Contrast Checker](https://webaim.org/resources/contrastchecker/)


* **Deque Systems (axe):** The creators of axe-core, the industry standard for automated accessibility testing. Their documentation is invaluable for developers.
* *Link:* [Deque Accessibility Resources](https://www.deque.com/resources/)
