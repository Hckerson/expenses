# expenses

Records expenses in a JSON file and summarises them by category and month.

```
expenses add 12.50 groceries "Weekly shop"
expenses summary --month 2026-11
```

C# ladder project 1. The requirements and the done-when list are in [docs/brief.md](docs/brief.md).

## Commands

| Task      | Command                                                                |
| --------- | ---------------------------------------------------------------------- |
| Run       | `dotnet run --project src/Expenses -- <command>`                 |
| Test      | `dotnet test`                                                          |
| Benchmark | `dotnet run -c Release --project benchmarks/Expenses.Benchmarks` |
| Lint      | `dotnet build`                                                         |
| Format    | `dotnet format`                                                        |

`Directory.Build.props` supplies the target framework, nullable references, the .NET analyzers and `TreatWarningsAsErrors`. The repo rules `STARTER001`–`003` (no comments, no `dynamic`, no `Console` outside `Program.cs`) live in `tools/Starter.Analyzers`, copied from `c#-setup` by its `apply.ps1`.
