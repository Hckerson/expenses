# expenses

C# ladder project 1: a console expense tracker that proves modern C# (records, classes and structs, LINQ, pattern matching, nullable references, System.Text.Json). The requirements and the done-when list are in `docs/brief.md`. The full ladder is in `../../c#-setup/docs/csharp-ladder.md`.

## How we work

- I'm learning. I write the code; you review it like a senior engineer reviewing a pull request.
- When I'm stuck, give a hint that points at the concept. Write code only when I ask for it.
- Review against `docs/brief.md`: every requirement, every done-when item, and the "explain afterwards" questions.
- When a done-when item is met, tick its box in `docs/brief.md`.

## Rules

1. **No comments.** Code reads on its own; if it doesn't, rename or restructure. `STARTER001` fails the build on any `//`, `/* */` or `///`.
2. **No `dynamic` and no unchecked casts.** Take `object` only when you must and narrow it with pattern matching. `STARTER002` enforces `dynamic`.
3. **Nullable references stay on.** Fix the flow instead of reaching for `!`.
4. **Only `Program.cs` touches `Console`.** Everything else writes to the `TextWriter` it is handed. `STARTER003` enforces it.
5. **No magic values.** Defaults, formats, file names and messages are named constants.
6. **One type per file**, named after the type, with a file-scoped namespace matching the folder.
7. **Packages go in with `dotnet add package`**, never a hand-edited `PackageReference`. FluentAssertions v8 is paid; assert with xUnit's `Assert`.

## Before you commit

No git hooks run. Gate manually, in this order:

1. `dotnet format --verify-no-changes`
2. `dotnet build`
3. `dotnet test`

CI runs the same three on every push.
