# Release process

## Public compatibility contract

The blog's public contract is its rendered site, not its source tree or build
tool. Preserve:

- The canonical host (`https://blog.pownas.se`), post permalinks in
  `/:year/:month/:day/:title/` form, category URLs under `/kategori/`, and
  published pages such as `/alla-inlagg/`.
- The Atom feed at `/feed.xml`, pagination under `/sida/:num/`, and working
  links between posts, categories and the homepage.
- Publishing Markdown posts and pages through the repository's documented
  workflow, including the metadata used to render them.

Moving source files or changing the generator is not, by itself, a breaking
change if those outputs and publishing behavior remain compatible. Changes to
the URLs, feed, or publishing contract require explicit compatibility review;
mark them as breaking and reserve a major version.

## Historical v1 boundaries

The repository currently has no Git tags or GitHub Releases. These are the
recommended annotated-tag targets and the corresponding changelog summaries.
The changelog dates below are the dates of the selected boundary commits.
Create the tags and GitHub Releases only after reviewing the targets and notes;
do not move an existing tag.

| Version | Boundary commit | Reason |
| --- | --- | --- |
| `v1.0.0` | [`c30e5c11cfdfab18676345d49bd5f80b2daec958`](https://github.com/pownas/blog.pownas.se/commit/c30e5c11cfdfab18676345d49bd5f80b2daec958), 2022-05-30 | Establishes the Jekyll Minima layout baseline. |
| `v1.1.0` | [`55179bbfb9972413148e04b51611cf3fa04910e0`](https://github.com/pownas/blog.pownas.se/commit/55179bbfb9972413148e04b51611cf3fa04910e0), 2025-06-14 | Adds the category-based publishing experience, navigation and styling. This is a backwards-compatible feature release. |
| `v1.2.0` | [`042d3b3564b99aa69e1d7359bae3772de5a84a26`](https://github.com/pownas/blog.pownas.se/commit/042d3b3564b99aa69e1d7359bae3772de5a84a26), 2026-12-14 | Captures the pre-v2.0 site, including the page/layout work ([`c0485a9`](https://github.com/pownas/blog.pownas.se/commit/c0485a920980017fdc6daa2143c3e7d45d129cc4), 2026-04-30), source move ([`1105f53`](https://github.com/pownas/blog.pownas.se/commit/1105f538e2212511df2d81f632a7f677a79cb518), 2026-05-10), responsive navigation ([`c302e4c`](https://github.com/pownas/blog.pownas.se/commit/c302e4c312cf50baa0092b6337004110200fd3f6), 2026-06-28) and later post improvements. The source/build layout changed, but the public contract above remains the compatibility boundary. |

`v1.2.0` is based on the last reviewed pre-migration `master` commit, not on
the navigation milestone alone. The ongoing Bevel/.NET migration in issue #55
and PR #56 is excluded; its version boundary must be decided separately after
the migration is reviewed. Do not merge the migration to `master` before this
release-history work is complete.

## Future releases

Release Please runs on pushes to `master` and opens or updates a release pull
request from Conventional Commits. The release pull request is the review gate: merging it updates `CHANGELOG.md`,
creates the SemVer tag and publishes the GitHub Release. The manifest and
`version.txt` start at `1.2.0`; `bootstrap-sha` is the pre-migration `master`
commit above, so the first run does not recreate a historical v1 release. A
feature release will be `v1.3.0`; grouped fixes may produce a `v1.2.x` patch
release first.

The default versioning strategy maps `feat` to MINOR, `fix` to PATCH, and `!`
or a `BREAKING CHANGE:` footer to MAJOR. A breaking change overrides the
ordinary type. `docs`, `chore`, `test`, `build`, `ci` and similar maintenance
types do not cause a version bump unless the reviewed change affects the
documented public contract. Group ordinary independent fixes into a patch
release rather than tagging every fix.

Keep commit and pull request titles concise, for example
`feat(nav): add responsive category menu`. The title is the canonical release
signal for squash merges. Put user impact in the pull request description.
The Conventional Commit title workflow checks titles before merge.

Generated release notes must be reviewed against the merged changes. Keep
user-facing entries under Keep a Changelog 1.1.0 headings (`Added`, `Changed`,
`Deprecated`, `Removed`, `Fixed`, `Security`); describe breaking changes under
`Changed`. Hide maintenance-only entries. Never add unsupported claims or use
AI to invent release-note content. The repository has not run the release
workflow as part of this change, so the first release PR should be checked
before it is merged.
