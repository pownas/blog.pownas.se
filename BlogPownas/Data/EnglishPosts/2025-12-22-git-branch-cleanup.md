---
title: Git branch cleanup
date: '2025-12-22T20:07:10+02:00'
translationId: 2025-12-22-git-branch-rensning
tags: ["git", "GitHub", "programmering"]
---

Here's a simple way to clean up local Git branches on your computer using PowerShell: 
<!--more-->

```ps
git checkout main

git pull origin main

## Via PowerShell: 
git branch --merged main | Select-String -NotMatch "main|^\*" | ForEach-Object { git branch -d $_.Line.Trim() }

## Rensa sedan upp i remote, de som inte längre finns kvar: 
git fetch --prune
```

Or clean up using Bash: 

```bash
git checkout main

git pull origin main

## Via bash: 
git branch --merged main | grep -v "^\*" | grep -v "main" | xargs git branch -d

## Rensa sedan upp i remote, de som inte längre finns kvar: 
git fetch --prune
```

Show which branches have already been merged into main: 
```bash
git branch --merged main
```

A couple of useful commands for checking Git history as well: 
```bash
git status

tig
```

`tig` shows a tree view of the Git history.

I hope these commands are useful to you.
