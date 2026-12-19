# Repository contribution instructions

- Write commit messages and pull request titles in Conventional Commit format:
  `type(scope): short imperative summary`. Use a lowercase type such as `feat`,
  `fix`, `docs`, `refactor`, `test`, `build`, `ci` or `chore`; scope is optional.
- Use `feat` for backwards-compatible user-facing functionality (`MINOR`), `fix`
  for backwards-compatible bug fixes (`PATCH`), and `!` or a `BREAKING CHANGE:`
  footer for incompatible changes (`MAJOR`). Breaking changes take precedence.
  Documentation, tests, chores and similar types do not cause a release by
  themselves. Independent fixes may be grouped into one patch release.
- Keep titles concise. Explain user impact in the pull request description.
  For squash merges, make the pull request title the canonical Conventional
  Commit message.
- Update the root `CHANGELOG.md` through the Release Please release PR. Keep
  entries user-facing and use the Keep a Changelog headings. Review generated
  notes for accuracy; put breaking changes under `Changed`. Never infer details
  or add release-note claims not supported by the reviewed changes.
- Preserve the public URL, feed and publishing contract documented in
  [`docs/release-process.md`](../docs/release-process.md). Coordinate any
  incompatible change or v2.0 version boundary with issue #55; do not include
  the v2 migration in a v1.x release.
