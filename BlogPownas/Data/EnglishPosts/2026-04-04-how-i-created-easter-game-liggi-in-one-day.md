---
title: How I Created the Easter Game **Liggi 🐤** in Just One Day
date: '2026-04-04T09:58:52+02:00'
translationId: 2026-04-04-webbspel-liggi
tags: ["csharp", "dotnet", "programmering"]
---

It was Saturday, April 4, 2026 – the day before Easter Sunday – and we had visitors at home. I noticed that my partner's niece was mostly glued to her tablet, and suddenly it hit me: why not channel that screen time into something unique? Why not build a little Easter game just for her, right on the web?
<!--more-->

The idea had taken hold. I sat down at my computer, opened my code editor, and started building. The result was **Liggi**!

You can try playing it yourself right in your browser (it works on both computers and tablets, of course): [https://pownas.se/spel/liggi](https://pownas.se/spel/liggi)

## The gameplay: Eggs, chicks, and a very angry rooster 🐓

The original idea was to make a fairly simple "catching game" for children, but it quickly evolved into a point-and-click adventure (which also supports WASD/arrow keys for those of us playing on a computer). The game gets a little more challenging as you progress:

1. **Collect the eggs:** On each level, you have to find all the hidden eggs. Each egg gives you a little clue about the animals of Easter!
2. **Catch the friendly chicks:** They chirp and run around, but they need a little help.
3. **Watch out for the Rooster:** There's an angry rooster guarding the area. If he spots you, he'll start chasing you – and if he catches you, it's *Game Over*.
4. **Win the chocolate egg:** Once you've collected all the eggs, you unlock the goal and are rewarded with a big, delicious chocolate egg. 🍫

## The development process and AI as a coding buddy 🤖

The entire game was built in plain HTML, CSS, and JavaScript, using an HTML5 Canvas as its foundation. If you look at my [commit history on GitHub](https://github.com/pownas/webbgame-html/commits), you'll quickly see that I got help from a digital assistant that day. I teamed up with **GitHub Copilot**, which worked as an excellent pair programmer.

Here are some highlights of how the game took shape over the course of the day:

* **Quick start:** With Copilot's help, we put together a basic game loop, canvas rendering, and CSS styling in record time.
* **From static to adventure:** The game was redesigned during the day to become a point-and-click game with a whole world to explore, instead of just a boring, static screen.
* **Procedural levels & AI movement:** We added logic for the chicks to move randomly, along with the rooster's *chase behavior* mechanic, which makes him move toward the player based on proximity.
* **The details that make it work:** To make the game run smoothly, I implemented frame-rate independence using `performance.now()`, fixed the collision radii, and made sure the game adapts and scales nicely to any screen size – a must when the target audience plays on tablets!

## The final result

After a few intense hours of coding, tinkering with collision detection, and fine-tuning the rooster's speed, the game had a fully working loop from the first level to the victory screen. It was fantastic to see how quickly you can go from a spontaneous idea at the breakfast table to a fully playable, colorful web game.

Go ahead and [play 🐥 Liggi 🐤](https://pownas.se/spel/liggi) too, and see if you can outsmart the angry rooster and grab the chocolate egg!

Happy Easter! 🐣
