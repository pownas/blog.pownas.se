---
title: Using HTML data-* attributes and the DOM dataset property
date: '2024-12-03T00:00:00+00:00'
tags: ["html", "javascript", "programmering"]
summary: A practical introduction to storing custom data in HTML and reading it through JavaScript's dataset property.
---

HTML `data-*` attributes let you store extra information on an element. JavaScript exposes those values through the element's `dataset` property.

<!--more-->

For background, see the MDN guides on [using data attributes](https://developer.mozilla.org/en-US/docs/Learn/HTML/Howto/Use_data_attributes) and the [`HTMLElement.dataset` API](https://developer.mozilla.org/en-US/docs/Web/API/HTMLElement/dataset).

## HTML syntax

Any attribute whose name starts with `data-` is a data attribute. For example:

```html
<article
  id="electric-cars"
  data-columns="3"
  data-index-number="12314"
  data-parent="cars">
</article>
```

## Reading values in JavaScript

Read a value using the part of the attribute name after `data-`. Dashes followed by a lowercase letter become camel case:

```js
const article = document.querySelector("#electric-cars");

article.dataset.columns; // "3"
article.dataset.indexNumber; // "12314"
article.dataset.parent; // "cars"
```

For example, `data-abc-def` corresponds to `dataset.abcDef`. Other dashes remain unchanged. The attribute's value is always exposed as a string.

## Setting and removing values

Although `dataset` itself is read-only, its individual properties can be changed. Setting a property updates the HTML attribute, and deleting it removes the attribute:

```js
const element = document.querySelector("#user");

element.dataset.dateOfBirth = "1960-10-03";
delete element.dataset.dateOfBirth;
```

Once you understand the name conversion rules, `data-*` attributes are a straightforward way to associate small pieces of custom data with HTML elements.