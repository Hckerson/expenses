# Brief: console expense tracker

C# ladder project 1. Expected time: two to three days.

## What it does

```
expenses add 12.50 groceries "Weekly shop" --date 2026-11-29
expenses list --category groceries --from 2026-11-01
expenses summary --month 2026-11
expenses remove 7
```

It keeps expenses in a JSON file (`expenses.json` in the current folder, or whatever `--file` names) and answers questions about them.

## Requirements

1. **The right type for each job.** `Money` is a `readonly record struct` holding a `decimal` amount and a currency code. `Expense` is a `sealed record`. The ledger, which owns the list and changes it, is a `class`. `Category` is an `enum`. Nothing mutable is a record.
2. **Money is never a `double`.** Amounts are `decimal`. Adding two `Money` values in different currencies throws.
3. **Nullable references stay on, with zero `!`.** An expense's note is `string?`. Parsing input returns `null` or a result type instead of throwing.
4. **Commands are parsed with pattern matching.** One `switch` expression over `args` using list patterns (`["add", var amount, var category, ..]`). No parsing library, no `if`/`else` ladder.
5. **Queries are LINQ.** Filtering by category and date range, grouping by category and month for `summary`, and the totals.
6. **Persistence is source-generated System.Text.Json.** A `JsonSerializerContext` does the work, with camelCase names and enums as strings. A missing file is an empty ledger. A save writes a temporary file and moves it over the old one, so a crash never leaves a half-written ledger.
7. **Only `Program.cs` touches `Console`.** Everything else writes to a `TextWriter` it is handed, so tests capture output with a `StringWriter`. `STARTER003` enforces it.
8. **Bad input never crashes.** An unknown command, a bad amount or date, or a corrupt file prints one line to stderr and exits with code 1. Output is identical on every machine: invariant culture, sorted by date and then id.

## Done when

- [ ] `dotnet build` passes under the analyzers and `TreatWarningsAsErrors`, with no `#pragma`, `NoWarn` or `!` added.
- [ ] Tests cover command parsing: every command, missing arguments, bad amounts, bad dates, unknown commands.
- [ ] A test proves saving and loading a ledger gives back records equal to the originals.
- [ ] Tests cover the summary maths, including an empty ledger and mixed currencies being rejected.
- [ ] A BenchmarkDotNet run with `[MemoryDiagnoser]` in `benchmarks/Expenses.Benchmarks` compares summing 1M `Money` values as a `record struct` and as a `record class`.
- [ ] `dotnet test` passes in CI.
- [ ] The README gives the benchmark numbers, an architecture diagram, and explains one trade-off.

## What you should be able to explain afterwards

These come up in interviews.

- When to choose a record, a record struct or a class, and what `with` actually copies.
- Value equality vs. reference equality, and what the compiler generates for a record.
- What `readonly` on a struct buys you, and when a struct gets boxed. The benchmark shows the cost.
- Why money is `decimal` and not `double`.
- What nullable reference types catch at compile time, and why `!` only silences the compiler.
- LINQ's deferred execution: when the query runs, and what happens when you enumerate it twice.
- Why source-generated System.Text.Json beats reflection for startup time, trimming and AOT.

## Stretch goals

- Publish with Native AOT and compare startup time and binary size against the normal build.
- Import a bank CSV export, parsing it with `Span<char>` instead of `string.Split`.
- Monthly budgets per category, with a warning when one is exceeded.
