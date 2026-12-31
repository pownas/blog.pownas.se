---
title: Rich text editor - document.execCommand()
date: '2025-09-27T21:40:22+02:00'
translationId: 2025-09-27-rich-text-editor
tags: ["html", "ai", "javascript", "programmering"]
---

How I created a Rich Text Editor with the browser's built-in APIs and Copilot...

Building your own rich-text editor is a classic web development project – but today it's easier than ever thanks to modern browser APIs and smart help from GitHub Copilot.  
<!--more-->
Here I explain how I created my editor, which you can try here: [Demo – Rich Text Editor](https://www.pownas.se/chat-gpt/rich-text-editor) (or read the code 👨‍💻: [rich-text-editor/index.html](https://github.com/pownas/pownas.se-static-github-pages/blob/main/docs/chat-gpt/rich-text-editor/index.html))

![A rich text editor](/img/blogposts/2025-09-27-rich-text-editor.png)  

## Inspiration and goals

I wanted a simple but powerful editor where you can:
- Write and format text directly in the browser (bold, italic, underline)
- Create lists and links, and control text alignment
- Do it all without external frameworks – just HTML, CSS, and JavaScript

## Step 1 – Explore the browser APIs

Browsers have long had the built-in `contenteditable` attribute, which makes an element editable. With `document.execCommand()` you can also programmatically control formatting, create links and lists, and adjust the appearance of text.

Example:
```js
document.execCommand('bold');
document.execCommand('insertOrderedList');
document.execCommand('createLink', false, 'https://example.com');
```

## Step 2 – Quick prototype with Copilot

I used GitHub Copilot to:
- Generate HTML for buttons and toolbars
- Write JavaScript that connects button clicks to the right commands
- Get suggestions for CSS for a clean, simple design

Copilot was perfect for quickly trying out ideas and getting code examples for everything from `contenteditable` handling to adding new toolbar features.

## Step 3 – Design and usability

I focused on clear buttons, attractive colors, and ease of use. No login or backend is needed – just start writing!

The image above shows the result: a clean, easy-to-use interface where you can easily format your text.

## Step 4 – Features and expansion

With Copilot, it was easy to add more features:
- Buttons for left, right, and centered text
- Bulleted and numbered lists
- Automatic link handling

It's all controlled by a few lines of JavaScript and the built-in APIs – easy to understand and develop further.

## Summary

Creating your own rich-text editor is a perfect project for exploring browser capabilities and learning about DOM manipulation.  
With Copilot as a coding buddy, the journey was both more fun and faster!

Want to try it yourself?  
👉 [Try my Rich Text Editor here!](https://www.pownas.se/chat-gpt/rich-text-editor)  
 (or read the code 👨‍💻: [rich-text-editor/index.html](https://github.com/pownas/pownas.se-static-github-pages/blob/main/docs/chat-gpt/rich-text-editor/index.html))


More info:  
[MDN Web Docs - document.execCommand() method](https://developer.mozilla.org/en-US/docs/Web/API/Document/execCommand)  
[MDN Web Docs - HTML contenteditable global attribute](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Global_attributes/contenteditable)
---

*Have questions, want to see the code, or build on it? Feel free to comment!*
