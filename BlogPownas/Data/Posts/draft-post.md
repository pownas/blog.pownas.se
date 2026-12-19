---
title: An Unpublished Draft
date: 2026-01-12
authorId: you
summary: A draft; the DropDrafts processor removes it from Release exports.
tags:
  - draft
draft: true
---
This draft is visible in `dotnet watch` and Debug builds, but not in a Release export (`dotnet run -c Release -- --bevel-build`) or a publish export, because the `DropDrafts` processor removes drafts outside Development.
