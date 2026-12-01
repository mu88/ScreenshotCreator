# ScreenshotCreator — Repo Context

## Shared personal instructions
- The owner's shared personal instructions live in [mu88/dotfiles](https://github.com/mu88/dotfiles/tree/main/AI/Shared/instructions). If not already in context, consult the files relevant to the task and their applicability. See `.github/instructions/` for repository-scoped guidance.
- Repository-specific exceptions take precedence. Do not assume another contributor has the owner's local setup. If a referenced file is unavailable, report the limitation and continue with the repository instructions.

## Project Structure
- Two projects: `ScreenshotCreator.Logic` (all business logic, all types `internal`) and `ScreenshotCreator.Api` (entry point, configuration, `Program.cs`).
- `InternalsVisibleTo("Tests")` is declared in `ScreenshotCreator.Logic.csproj` — never make Logic types `public` unless they are also consumed by `Api`.

## Testing
- Three `WebApplicationFactory<Program>` subclasses already exist: `WebApplicationFactoryForAny`, `WebApplicationFactoryForOpenHab` (integration tests), and shared helpers in `Shared.cs`. Follow these patterns for new integration tests.
- System tests are Playwright-based and live in `PlaywrightTests.cs`. They require the container image to be built first — derive the exact command from `Playwright.yml`. Do **not** run them locally without the container.

## Analyzer Pitfalls
- CA1861: inline `new[]` in attributes/method calls is forbidden — extract to `static readonly` fields. The established pattern is a dedicated `ValidationErrorMessages` class with `static readonly string[]` arrays.
- `TypedResults.ValidationProblem()` returns HTTP **400**, not 422 — write integration test assertions accordingly.
