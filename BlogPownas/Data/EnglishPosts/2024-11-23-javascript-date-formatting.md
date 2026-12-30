---
title: JavaScript date formatting with toLocaleDateString()
date: '2024-11-23T00:00:00+00:00'
tags: ["javascript", "programmering"]
translationId: 2024-11-23-javascript-datum
---

Information about dates and times, and formatting in JavaScript (for example, when using an API):
<!--more-->
https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Date/toLocaleDateString

How you could format dates in JavaScript:


```js
const event = new Date(Date.UTC(2012, 11, 20, 3, 0, 0));
const options = {
  weekday: 'long',
  year: 'numeric',
  month: 'long',
  day: 'numeric',
};

console.log(event.toLocaleDateString('de-DE', options));
// Expected output (varies according to local timezone): Donnerstag, 20. Dezember 2012

console.log(event.toLocaleDateString('sv-SE', options));
// Expected output (varies according to local timezone): torsdag 20 december 2012

console.log(event.toLocaleDateString(undefined, options));
// Expected output (varies according to local timezone and default locale): Thursday, December 20, 2012

```
