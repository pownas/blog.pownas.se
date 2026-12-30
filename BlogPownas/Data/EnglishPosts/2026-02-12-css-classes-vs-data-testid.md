---
title: 'CSS classes vs. data-testid: How to choose the right selectors for robust E2E tests'
date: '2026-02-12T00:00:00+00:00'
translationId: 2026-02-12-css-vs-data-testid
tags: ["testning", "frontend", "best-practices", "web", "programmering"]
---

CSS classes are for styling, not testing – it's time we started using `data-testid`

![Visualizing data-testid](/img/blogposts/2026-02-13-CSS--vs--data-testid.png)
<!--more-->

We've all been there. It's Friday afternoon, a new feature is about to be deployed, and suddenly the CI/CD pipeline turns red. The tests are failing.

Why? Did the code break? No. A frontend developer renamed a CSS class from `.submit-btn` to `.confirm-button` because it sounded better with the new design. Your automated test, which relied on that CSS class, just crashed.
<!-- Eller så höll vi på att utveckla dark mode på webben, och någon hade missat att kolla de där sista "egde case", för att det saknades tester som täckte vissa av våra knappar på sidan. -->

This is pretty much the definition of a **fragile test**. It breaks not because the functionality is broken, but because the implementation has changed.

The solution is called `data-testid`. In this post, we'll go through why you should start using dedicated test attributes and how they make your codebase more robust.


## The problem with traditional selectors

When we write E2E (End-to-End) or integration tests, we have to tell the testing tool (such as Cypress, Testing Library, Playwright, or Selenium) which element on the page to interact with.

Historically, we've used whatever was available:

* **CSS classes:** `cy.get('.btn-primary')`.
	* *Problem:* Classes are for styling. They often change when the design is updated. They're not unique.
* **HTML tags:** `cy.get('button').click()`.
	* *Problem:* Far too general. What happens when you add another button to the page?
* **Hierarchy/XPath:** `cy.get('div > div:nth-child(3) > span > button')`.
	* *Problem:* A nightmare. The slightest change to the HTML structure (an extra `<div>` for layout) breaks the test.
* **IDs:** `cy.get('#submit-order')`.
	* *Problem:* Better, but IDs are often used for functionality (JS hooks) or anchor links. They can also be generated dynamically by frameworks, which makes them unreliable.

**What they all have in common:** All these methods tightly couple your tests to the *implementation* (how it looks or is built) rather than the *intention* (what the element does).


## The solution: A `data-testid` contract

`data-testid` (or `data-cy`, `data-test-id` – it goes by many names) is a custom HTML5 attribute whose sole purpose is to act as an anchor for automated tests.

```html
<button class="btn btn-blue large confirm-purchase">Köp nu</button>

<button data-testid="confirm-purchase-button" class="btn btn-blue large">Köp nu</button>
```

By using this attribute, you create a contract between development and testing (QA).
When a developer sees a data-testid in the code, it clearly signals: "This element is used by a test. If I remove or change this attribute, a test will break."
The biggest benefits
1. Decoupling and stability
This is the biggest benefit. You can completely redesign your site, switch from Bootstrap to Tailwind, and change the entire HTML structure. As long as the button still has its data-testid="purchase-btn", the test will pass. Your tests become resilient to change.
2. Clarity and intent
Compare these two selectors in a PlayWright test file (C#):
 * `page.Locator(".modal-footer > .btn-success").Click()`
 * `page.GetByTestId("accept-terms-modal-button").Click()`
 or in a Cypress test file:
 * `cy.get('.modal-footer > .btn-success').click()`
 * `cy.get('[data-testid="accept-terms-modal-button"]').click()`
Which of these is easiest to understand six months later? `'.modal-footer > .btn-success'` or `"accept-terms-modal-button"` The dedicated attribute describes what the element is for, not where it happens to be right now.
3. Faster test development
Testers/QA engineers don't have to guess complex CSS selectors or ask developers to add unique IDs. They can easily find the elements they need, and if they're missing, it's clear what needs to be added.
But wait... what happened to accessibility (A11y/WCAG)?
There's an important nuance here. In modern testing practices (especially popularized by Kent C. Dodds and Testing Library), there is a hierarchy of selectors.
The data-testid attribute is great, but it actually shouldn't be your first choice.
The golden rule is: Test your application the way a user uses it.
A user (especially one using a screen reader) doesn't look for CSS classes or hidden data attributes. They look for buttons with the text "Save" or form fields with the label "Email".
The priority order for selectors:
 * Use semantic roles and labels (BEST):
   * `getByRole('button', { name: /spara/i })`
   * `getByLabelText('Användarnamn')`
   * Why? If you can select the element based on its accessibility role, you know your test works AND that your app is accessible. Two birds with one stone.
 * Use `data-testid` (NEXT BEST):
   * Sometimes semantic roles can't be used. You may need to click a `<div>` acting as a custom dropdown, or a `<span>` displaying an error message without a clear role.
   * This is where `data-testid` shines. It's your "escape hatch" when semantic HTML isn't enough.

## How can we visualize the page's `data-testid` attributes?
There are several ways to do this, depending on whether you want a dedicated tool (extension) or a quick solution right in the browser.

Here are the best ways to visualize `data-testid` attributes:

### 1. Browser extension (recommended)

The most convenient way is to use an extension built specifically for this.

* **Testing Playground:** This is the "gold standard" if you work with *Testing Library*, Cypress, or Playwright.
* **How it works:** It adds a tab to DevTools, but also has a "pick" function that highlights elements and suggests the best possible selector (usually `data-testid`).


* **Bird eats Bug** or **CSS Scan:** These are more general-purpose tools that can be configured to show attributes, but Testing Playground is usually best for test attributes.


### 2. "The quick hack" (CSS in the console)

If you don't want to install an extension, you can visualize all `data-testid` attributes by pasting a small CSS snippet into your browser's console.

This script draws a red outline around every element with the attribute and displays the ID's name above the element.

**Do this:**

1. Open DevTools (F12) -> Go to **Console**.
2. Paste the following code and press Enter:

```javascript
var style = document.createElement('style');
style.innerHTML = `
  [data-testid] {
	outline: 3px solid #ff00ff !important; /* Lila ram */
	position: relative !important;
  }
  [data-testid]::after {
	content: attr(data-testid);
	position: absolute;
	top: -20px;
	left: 0;
	background: #ff00ff;
	color: white;
	padding: 2px 5px;
	font-size: 12px;
	font-weight: bold;
	z-index: 9999;
	pointer-events: none;
	white-space: nowrap;
	border-radius: 3px;
	box-shadow: 0 2px 4px rgba(0,0,0,0.2);
  }
`;
document.head.appendChild(style);

```

> **Tip:** If your team uses `data-cy` (for Cypress), `data-test`, or another unique HTML attribute instead, just replace `data-testid` in the code above with the attribute you use.

![Visualizing data-testid](/img/blogposts/2026-02-12-CSS--vs--data-testid.png)


### 3. Create a "bookmarklet"

If you do this often, you can save the code above as a bookmark in your browser.

1. Create a new bookmark.
2. In the URL/Address field, paste the code below (it's the same code as above, but compressed into one line):

```javascript
javascript:(function(){var style=document.createElement('style');style.innerHTML='[data-testid]{outline:3px solid #ff00ff!important;position:relative!important}[data-testid]::after{content:attr(data-testid);position:absolute;top:-20px;left:0;background:#ff00ff;color:white;padding:2px 5px;font-size:12px;font-weight:bold;z-index:9999;pointer-events:none;white-space:nowrap;border-radius:3px;box-shadow:0 2px 4px rgba(0,0,0,0.2)}';document.head.appendChild(style);})();
```

Now you can simply click the bookmark when you're in your application to light up all the test IDs.


### 4. Search using DevTools (Elements panel)

If you just want to find them quickly without a visual overlay:

1. Press `Ctrl + F` (or `Cmd + F` on Mac) in the **Elements** tab.
2. Search for `[data-testid]`.
3. The browser will highlight them one by one in the DOM tree and scroll to them on the page.

> **Tip:** Would you like me to adjust the CSS code above to also include other attributes such as `data-cy` or `aria-label`?


## Summary
Using CSS classes for testing is like building a house on a foundation of sand. It works until the wind changes.
By making data-testid standard practice in your development process, you get:
 * Fewer false negatives when the design changes.
 * Clearer and more readable test code.
 * Better collaboration between Dev and Test (QA).
It's a small investment of time when writing the HTML, but it pays off tenfold through reduced test maintenance over time.

Feel free to start using it today. Your future self (and your Test(/QA) department) will thank you.

### More information
* PlayWright - Locators: https://playwright.dev/docs/locators
* Cypress - Find/Get: https://docs.cypress.io/api/commands/find
* Testing Library - Queries: https://testing-library.com/docs/queries/about
