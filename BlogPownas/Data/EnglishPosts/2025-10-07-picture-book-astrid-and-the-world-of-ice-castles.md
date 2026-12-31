---
title: 'Picture book: Astrid and the World of Ice Castles'
date: '2025-10-07T23:44:22+02:00'
translationId: 2025-10-07-bilderbok-saga-astrid-och-isslottet
tags: ["livsstil", "ai", "html", "javascript", "css", "programmering"]
---

How I created "Astrid and the World of Ice Castles" – an AI-generated picture book made with just HTML, JavaScript, and CSS.

When my girlfriend's niece and nephew discovered how much fun it is to read AI-generated picture books, I had an idea: why not create an interactive book of my own right on the web? The result was ["Astrid and the World of Ice Castles"](https://www.pownas.se/chat-gpt/bilderbok/astrid-och-isslottens-varld) ([https://www.pownas.se/chat-gpt/bilderbok/astrid-och-isslottens-varld](https://www.pownas.se/chat-gpt/bilderbok/astrid-och-isslottens-varld)), a storybook where both the text and images are created by AI – and everything is built with just **one HTML, one JavaScript, and one CSS file** (see: [Pownas - GitHub](https://github.com/pownas/pownas.se-static-github-pages/tree/main/docs/chat-gpt/bilderbok/astrid-och-isslottens-varld)).  
<!--more-->

## The idea: A magical book that lives on the web

The child in question had been fascinated by Google Gemini's ability to create stories and pictures (via storybooks). I wanted to take that a step further:  
- **An interactive book** that can be read directly in the browser  
- **AI-generated images and text** that create a unique experience  
- **Simple technology** – no frameworks, just the web (HTML, JS, CSS)

## Step 1 – Plan the structure

First, I sketched out how the book would work:
- Each page has an image and text
- The reader can flip through the pages
- One improvement suggestion is to load everything from a JSON structure in JavaScript, so it's easy to change the story

## Step 2 – GitHub Copilot as a co-creator

I used **GitHub Copilot** to write code snippets and get help with:
- How to build a simple image viewer in JavaScript  
- CSS to make the images and text look like a storybook  
- Navigation logic to flip through the pages of the book

Copilot was invaluable for quickly generating code, suggesting layouts, and proposing solutions to small problems.

## Step 3 – HTML, JavaScript, and CSS in a simple structure

The project consists of three files:

- **index.html**  
  The basic structure, with an element for the image, one for the text, and buttons to turn the pages.

- **style.css**  
  Book design: soft colors, a frame around the images, and large, readable text.

- **script.js**  
  Holds the entire story as a JS array/JSON. It also contains the logic to change pages and display the image and text.

<pre class="mermaid">
graph TD
    html[<b>index.html</b><br/>Basic structure: image, text, and navigation buttons]
    css[<b>style.css</b><br/>Book design: soft colors, image borders, and large, readable text]
    js[<b>script.js</b><br/>Story JS array/JSON and logic for changing pages and displaying images and text]

    html --> css
    html --> js
</pre>

Everything is hosted statically, so you can read the book directly without installation or a backend.

## Step 4 – AI-generated images and story

I generated the story and images using ChatGPT and DALL-E. I asked for fairy-tale texts and images in the style of children's books. The result was a magical journey for Astrid through the world of the ice castle.

## Conclusion

This project shows how easy it is to create interactive, AI-powered experiences on the web – with just three files and a little help from Copilot!  
The children loved flipping through and reading the book, and I learned a lot about both JavaScript and AI tools along the way.

**Give it a try – the code is minimal, and all you need is an idea!**

[Visit Astrid and the World of Ice Castles](https://www.pownas.se/chat-gpt/bilderbok/astrid-och-isslottens-varld)

Or browse the files at: 
[Pownas - GitHub](https://github.com/pownas/pownas.se-static-github-pages/tree/main/docs/chat-gpt/bilderbok/astrid-och-isslottens-varld)

---

*Have questions about how I made it, or want to create your own AI book? Feel free to comment!*
