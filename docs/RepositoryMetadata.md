# Repository Metadata (GitHub settings)

These are GitHub repository settings, not files - they can't be set by committing code.
Apply them once via the repository's **Settings** page after publishing.

## Suggested description

> Opinionated .NET 10 template: Vertical Slice Architecture, Handler Pattern, Result
> Pattern, JWT auth with rotating refresh tokens, EF Core/PostgreSQL, and a React + Vite UI -
> click "Use this template" and start building.

## Suggested topics

```
dotnet, aspnetcore, vertical-slice-architecture, clean-architecture, template,
dotnet-template, entity-framework-core, postgresql, jwt-authentication, react, vite,
csharp, typescript, dotnet-aspire, result-pattern, github-template
```

## Enabling "Use this template"

**Settings → General → Template repository** - check the box. This is what makes the green
**Use this template** button appear on the repository's main page.

## Social preview image

**Settings → General → Social preview**. A 1280×640px image works best. Suggested content:
the project name/wordmark, the tagline above, and a small diagram of the four layers (see
[`Architecture.md`](Architecture.md)) or a UI screenshot. No image is checked into this repo
by default - add one before the first public release if you want a polished link preview on
social media / Slack / Discord.

## Community Standards checklist

GitHub's **Insights → Community Standards** page checks for the files this repository
already includes:

- [x] `README.md`
- [x] `CODE_OF_CONDUCT.md`
- [x] `CONTRIBUTING.md`
- [x] `LICENSE`
- [x] `SECURITY.md`
- [x] Issue templates (`.github/ISSUE_TEMPLATE/`)
- [x] Pull request template (`.github/PULL_REQUEST_TEMPLATE.md`)

## Release strategy

- Tag releases as `vMAJOR.MINOR.PATCH` (e.g. `v1.0.0`), following
  [Semantic Versioning](https://semver.org/):
  - **MAJOR** - breaking changes to the architecture/conventions a generated project relies
    on (e.g. renaming `IHandler`, changing the Result pattern's public shape).
  - **MINOR** - backward-compatible additions (a new sample feature, a new doc, a new
    optional convention).
  - **PATCH** - bug fixes, dependency bumps, documentation fixes.
- Update [`CHANGELOG.md`](../CHANGELOG.md) under `[Unreleased]` as you go; move it under a
  new version heading when you cut a release.
- Create a GitHub Release for each tag, using the corresponding `CHANGELOG.md` section as
  the release notes body.
- Because this is a *template*, breaking changes are lower-stakes than in a library - a
  generated repository is a one-time snapshot, not a live dependency. Still, prefer additive
  changes so existing forks/generated repos can pull updates with `git merge`/`git rebase`
  if they choose to track the template.
