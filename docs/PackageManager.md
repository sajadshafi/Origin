# Package manager choice, and how it's wired through

## What changed

- `Origin.UI` ships with a `pnpm-lock.yaml`/`pnpm-workspace.yaml` and is documented
  assuming pnpm - that hasn't changed. What's new is that `dotnet new origin` can generate
  a project targeting **npm** or **yarn** instead, via a `PackageManager` choice parameter.
- `aspire/Origin.AppHost/AppHost.cs` no longer uses `Aspire.Hosting.NodeJs`'s `AddNpmApp`
  (which always invokes `npm`, and can't run a different package manager). It uses the
  generic `Aspire.Hosting` `AddExecutable("origin-ui", "pnpm", "../../src/Origin.UI", "run",
  "dev")` instead - `AddExecutable` runs any command, so the literal `"pnpm"` argument is
  simply the thing the `PackageManager` symbol substitutes at generation time.
- `.template.config/template.json`'s `PackageManager` symbol (`isRequired: true`, choices
  `pnpm`/`npm`/`yarn`, no default - same "prompt if omitted" shape as `ApiStyle`) has
  `"replaces": "pnpm"`, so every literal occurrence of the word `pnpm` in the generated
  output - `AppHost.cs`'s command argument, and every `pnpm install`/`pnpm run <script>`
  example in docs - gets swapped to the chosen manager. `pnpm-lock.yaml`/
  `pnpm-workspace.yaml` are excluded from generated output when a manager other than pnpm
  is chosen (an npm/yarn install run will generate its own correct lockfile; a stale pnpm
  one left behind would be actively misleading).

## Why not just spell all three package managers everywhere?

`dotnet new`'s `replaces` on a `parameter` symbol is a **global, literal, case-sensitive
string substitution** across every included file's content - there's no per-file or
per-sentence scoping. That means the checked-in repository text has to already read
correctly as the **pnpm** default (this repo's real, working state for a raw `git clone` -
no `dotnet new` processing ever touches a plain clone), and every other occurrence of the
literal word `pnpm` anywhere in the template's source becomes a candidate for substitution
whether that's wanted or not.

Two things follow from that constraint, both applied throughout this template's docs:

- **Never spell more than one of `pnpm`/`npm`/`yarn` as literal, standalone command names in
  the same sentence.** `dotnet new origin --ApiStyle controller --PackageManager pnpm` is
  fine (exactly one substitutable occurrence, and it stays syntactically valid no matter what
  it gets replaced with). A sentence like "choose pnpm, npm, or yarn" is not: picking `npm`
  would turn it into "choose npm, npm, or yarn" - not broken, but visibly wrong. Docs that
  need to describe the choice *itself* (as opposed to giving a runnable command example) do
  so without spelling any of the three names - see the "Using this as a template" section of
  the README, which points at `dotnet new origin -h` instead of enumerating the choices.
- **Never hardcode a package-manager-specific URL** (`https://pnpm.io/`, `https://yarnpkg.com/`,
  etc.) next to the literal word - `pnpm` is a substring of `https://pnpm.io/`, so a naive
  substitution would corrupt the domain into something that doesn't resolve (`npm` chosen
  would need `npmjs.com`, not `npm.io`, which doesn't exist). This template just doesn't
  hyperlink a specific package manager's site in generated docs.
- **Command examples that only work with the `run` keyword present are written that way
  everywhere** (`pnpm run dev`, never the pnpm/yarn-only shorthand `pnpm dev`) - `npm` doesn't
  support the no-`run` shorthand for arbitrary scripts, so writing the shorthand anywhere
  would silently break after substitution to `npm`.

This mirrors the reasoning in
[`Rename.md`](Rename.md)/`scripts/Rename-Template.ps1` for *not* using `dotnet new`'s
built-in `sourceName` renaming for the product name "Origin" - a literal, un-scoped
substitution over real English words (`AllowedOrigins`, "the request's origin") is unsafe in
exactly the same way. The difference here is `pnpm` isn't an English word that collides with
unrelated code, so a scoped `replaces` is safe *as long as the two rules above are followed*
everywhere the word appears.

## How to apply / notes for future changes

- If you add a new doc or code comment that mentions a package-manager command, write it as
  `pnpm install` / `pnpm run <script>` (single literal occurrence, `run` always present) -
  it will substitute correctly for all three choices.
- If you add a new file that only makes sense for one package manager (a lockfile, a
  manager-specific config file), add a matching `exclude` entry to
  `.template.config/template.json`'s `PackageManager != "pnpm"` modifier (or a new one, if
  the file is npm/yarn-specific rather than "everything but pnpm").
- Don't reintroduce `Aspire.Hosting.NodeJs`/`AddNpmApp` in `AppHost.cs` - it's npm-only and
  would silently ignore the `PackageManager` choice for whichever manager isn't npm.
