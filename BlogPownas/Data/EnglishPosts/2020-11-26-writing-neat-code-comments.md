---
title: Writing neat code comments
date: '2020-11-26T00:00:00+00:00'
tags: ["visual-studio", "programmering"]
translationId: 2020-11-26-skrivasnyggakommentarer
---

One tip when coding in Visual Studio is to write simple, clear comments so that others—and especially you—can understand the code later.
<!--more-->

All you do is type three slashes: /// on a new line before your method.

Then you get a nicely formatted comment for that method.

However, it is VERY IMPORTANT to check the comments every time you change a parameter in the method during refactoring, so that the comment matches what the method actually does.

## The result
```
	/// <summary>
	/// 
	/// </summary>
	/// <returns></returns>
```

Take care!
