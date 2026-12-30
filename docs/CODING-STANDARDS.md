# Coding Standards

Run `just check` before every push. CI runs the same recipes. `just format` fixes formatting.

| Tool | Checks | Config |
|------|--------|--------|
| `dotnet format` | C# layout, naming, unused usings | `.editorconfig` |
| `dotnet build -warnaserror` | Compiler warnings, nullability | `*.csproj` |
| .NET analyzers (`AnalysisMode` Recommended) | Likely bugs, such as culture dependent comparisons | `Directory.Build.props`, `.editorconfig` |
| xUnit | API behaviour | `tests/api.Tests` |
| Prettier | Astro, TypeScript and CSS layout | `web/.prettierrc.json` |
| `astro check` | Types in `.astro` and `.ts` files | `web/tsconfig.json` |
| ESLint | Unused variables, empty `catch` blocks and similar mistakes in `.astro` and `.ts` files | `web/eslint.config.mjs` |
| `node --test` | Frontend helpers | `web/tests` |

The tools decide about layout. The rules below cover what they cannot check.

## ASP.NET Core

- **Naming:** `PascalCase` for types, methods and constants, `_camelCase` for private fields. File-scoped namespaces.
- **Controllers stay thin:** read the request, call EF Core or a service, return a result. Shared logic goes to `Services/`.
- **Never return or accept entities.** Use records in `Dtos/` and map them in `Dtos/Mapping.cs`.
- **Validate at the boundary** with data annotations on request DTOs. `[ApiController]` then answers 400 by itself.
- **Status codes:** 201 for created, 204 for deleted, 400 for invalid input, 404 for missing. Errors are `{ "error": "..." }`.
- **Protect writes:** endpoints that manage the catalog need `[Authorize(Roles = AdminSeed.Role)]`.
- **Database calls are async.** Project with `.Select(...)` in list queries so only the needed columns are loaded.
- **Nullability is real:** use `is null` checks, and `!` only where a comment or the line itself shows why it is safe.
- **No secrets in `appsettings*.json`.** Use environment variables such as `Admin__Password`.

## Astro

- **Server first:** load data in the frontmatter through `src/lib/api.ts`. Add client code only for interaction.
- **Type the props** of every component with `interface Props`.
- **Client code lives in `src/scripts/`** and must keep working after a page transition.
- **Escape before `innerHTML`:** every API or user value goes through `escapeHtml`. Prefer `textContent`. Do not use `set:html` with API data.
- **Styles:** scoped `<style>` in the component, shared values as CSS variables in `src/styles/global.css`.
- **Shop texts and settings** belong in `src/lib/shop.config.ts`.
- **Accessibility:** real `<button>` and `<a>` elements, `aria-label` on icon buttons, `alt` on images.

## Tests

- Every bug fix and every new endpoint gets a test.
- API tests go through HTTP with `ShopFactory`, not directly to controllers.
- Test names state the behaviour: `Adds_updates_and_removes`.

## Git

- One logical change per commit, one topic per pull request.
- Commit messages are one line: `<type>: <description>` with `feat`, `fix`, `chore`, `docs`, `refactor` or `ci`.
- `main` only changes through pull requests, merged by rebase. No merge commits, no force pushes.
- Update a branch with `git rebase origin/main`, not with a merge.

The rules for `main` are in `.github/rulesets/main.json`. GitHub does not read this file by itself. Apply changes with:

```bash
id=$(gh api repos/{owner}/{repo}/rulesets --jq '.[] | select(.name == "main") | .id')
gh api -X PUT "repos/{owner}/{repo}/rulesets/$id" --input .github/rulesets/main.json
```
