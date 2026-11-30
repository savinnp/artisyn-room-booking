---
id: 028f0622
type: Guide
title: Code Conventions
description: The coding, testing and collaboration rules this repository follows, each with the file that shows it and whether a tool enforces it.
tags: [conventions, csharp, dotnet, blazor, ef-core, testing, commits, git, line-endings]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:05:00Z }
updated: { by: process:dev-document, at: 2026-11-30T18:49:33Z }
---

# Code Conventions

Write a change the way the surrounding code is already written. Each rule below names
its scope, a file that shows it, and how it holds: **observed** (a pattern across the
existing code, not checked by a tool), **decision** (confirmed by the developer at
launch), **harness rule** (set by the installed `/dev` skill), **configured** (a tracked
file makes a tool apply it) or **checked** (a command fails or reports otherwise).
Exceptions are listed with the rule.

## Projects and dependencies

One solution, `RoomBooking.slnx`, holds every project. The domain library depends on
nothing; the web app depends on the domain library; each test project depends on the
project it tests.

```mermaid
flowchart LR
    DT["tests/RoomBooking.Domain.Tests"] --> D["src/RoomBooking.Domain"]
    WT["tests/RoomBooking.Web.Tests"] --> W["src/RoomBooking.Web"]
    W --> D
    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
    class DT,WT context
    class D,W required
```

| Scope | Rule | Source | Holds |
| ----- | ---- | ------ | ----- |
| All projects | Source lives in `src/RoomBooking.<Name>`, tests in `tests/RoomBooking.<Name>.Tests`; namespaces follow project and folder (`RoomBooking.Web.Api`) | [RoomBooking.slnx](../../RoomBooking.slnx), [BookingEndpoints.cs](../../src/RoomBooking.Web/Api/BookingEndpoints.cs) | observed |
| All projects | `net10.0` with `<Nullable>enable</Nullable>` and `<ImplicitUsings>enable</ImplicitUsings>`, set in each `.csproj` (there is no shared `Directory.Build.props`) | [RoomBooking.Web.csproj](../../src/RoomBooking.Web/RoomBooking.Web.csproj) | observed |
| `src/RoomBooking.Domain` | No `PackageReference` or `ProjectReference`; no `using` of ASP.NET Core, EF Core or `RoomBooking.Web` | [RoomBooking.Domain.csproj](../../src/RoomBooking.Domain/RoomBooking.Domain.csproj) | observed; checked by `@architect`'s integrity grep |
| `src/RoomBooking.Web` | Blazor components and API endpoints reach the database only through `BookingService`, never through `RoomBookingDbContext`. `Program.cs` creates one context at startup for `EnsureCreatedAsync` | [BookingService.cs](../../src/RoomBooking.Web/Bookings/BookingService.cs), [Program.cs:26-29](../../src/RoomBooking.Web/Program.cs) | observed; checked by `@architect`'s integrity grep |

## C# style

| Scope | Rule | Source | Holds |
| ----- | ---- | ------ | ----- |
| C# types outside `Components/` | Classes and records are `sealed`; helper-only types are `static` (`BookingRules`, `BookingEndpoints`). Exceptions: Razor components and the top-level `Program` are not sealed; test classes vary (`BookingApiTests` is sealed, `BookingRulesTests` is not) | [Booking.cs](../../src/RoomBooking.Domain/Booking.cs), [BookingRules.cs](../../src/RoomBooking.Domain/BookingRules.cs) | observed |
| Services and `DbContext` | Dependencies arrive through a primary constructor | [BookingService.cs](../../src/RoomBooking.Web/Bookings/BookingService.cs), [RoomBookingDbContext.cs](../../src/RoomBooking.Web/Data/RoomBookingDbContext.cs) | observed |
| `BookingService` and endpoint handlers | Methods that return `Task` end in `Async` and take a `CancellationToken cancellationToken`, passed down to EF Core. Exceptions: Blazor event handlers in `Home.razor` take no token; xUnit test methods have no `Async` suffix | [BookingService.cs](../../src/RoomBooking.Web/Bookings/BookingService.cs), [BookingEndpoints.cs](../../src/RoomBooking.Web/Api/BookingEndpoints.cs) | observed |
| Comments | An XML `<summary>` where the name alone does not explain a type or member (`BookingRules.Validate`, `CreateBookingDto`, `BookingService`); self-explanatory members have none. Inline comments explain why, not what (the `BEGIN IMMEDIATE` note in `CreateAsync`) | [BookingRules.cs](../../src/RoomBooking.Domain/BookingRules.cs), [BookingService.cs](../../src/RoomBooking.Web/Bookings/BookingService.cs) | observed |
| Value objects | Request and error data are positional records (`BookingRequest`, `BookingError`, API DTOs) | [BookingRequest.cs](../../src/RoomBooking.Domain/BookingRequest.cs), [BookingEndpoints.cs](../../src/RoomBooking.Web/Api/BookingEndpoints.cs) | observed |

## Data, time and errors

| Scope | Rule | Source | Holds |
| ----- | ---- | ------ | ----- |
| Times | Booking times are office-local `DateTime` values with no UTC offset and no conversion. The API rejects a time whose `Kind` is not `Unspecified` | [Booking.cs](../../src/RoomBooking.Domain/Booking.cs), [BookingEndpoints.cs](../../src/RoomBooking.Web/Api/BookingEndpoints.cs) | observed; API rejection tested |
| Formatting | Dates, times, non-integer numbers in inline CSS, and times and minute counts inside rule messages use `CultureInfo.InvariantCulture`. Integers (length limits and ids in messages, `--room-count`, seat counts) are interpolated directly. Non-negative integers print the same in every culture; the 404 and unknown-room messages echo the requested id, which can be negative | [BookingRules.cs](../../src/RoomBooking.Domain/BookingRules.cs), [Home.razor](../../src/RoomBooking.Web/Components/Pages/Home.razor) | observed |
| Limits | `BookingRules.TitleMaxLength` and `OrganizerMaxLength` are the single source for column lengths and the form's `maxlength` | [RoomBookingDbContext.cs](../../src/RoomBooking.Web/Data/RoomBookingDbContext.cs), [Home.razor](../../src/RoomBooking.Web/Components/Pages/Home.razor) | observed |
| Validation | Rules return every broken rule as a `BookingError(Code, Message)` list instead of throwing; the message is a full sentence shown to the user as is | [BookingRules.cs](../../src/RoomBooking.Domain/BookingRules.cs), [BookingError.cs](../../src/RoomBooking.Domain/BookingError.cs) | observed |
| HTTP errors | Endpoint errors are ProblemDetails with all messages joined in `detail` and listed in `errors`: 400 invalid input or unknown room, 404 unknown booking, 409 overlap or less than the minimum gap from another booking of the same room. Framework errors (malformed JSON, unknown `/api` route) are ProblemDetails without an `errors` list | [BookingEndpoints.cs](../../src/RoomBooking.Web/Api/BookingEndpoints.cs), [Program.cs:36-38](../../src/RoomBooking.Web/Program.cs) | observed; tested in [BookingApiTests.cs](../../tests/RoomBooking.Web.Tests/BookingApiTests.cs) |
| Data access | One `DbContext` per operation from `IDbContextFactory<RoomBookingDbContext>`; reads use `AsNoTracking()`; delete uses `ExecuteDeleteAsync`; create checks overlap and the minimum gap and inserts inside one transaction | [BookingService.cs](../../src/RoomBooking.Web/Bookings/BookingService.cs) | observed; concurrency tested for same-slot creates; the gap check runs under the same lock |
| Schema | The schema comes from `EnsureCreatedAsync` at startup and `HasData` seeds the rooms; there are no migrations | [Program.cs](../../src/RoomBooking.Web/Program.cs), [RoomBookingDbContext.cs](../../src/RoomBooking.Web/Data/RoomBookingDbContext.cs) | observed |
| Configuration | The database path is `ConnectionStrings:RoomBooking`; a relative path resolves against the content root. The only environment value in code is the local default `Data Source=roombooking.db`, which mirrors `appsettings.json` | [appsettings.json](../../src/RoomBooking.Web/appsettings.json), [Program.cs:56](../../src/RoomBooking.Web/Program.cs) | observed; `CLAUDE.md` keeps "no new environment values in code" as a hard stop |

## Tests

| Scope | Rule | Source | Holds |
| ----- | ---- | ------ | ----- |
| All tests | xUnit `[Fact]` and `[Theory]` with `[InlineData]`; method names are underscore sentences stating the behavior (`Overlapping_booking_in_the_same_room_returns_409`) | [BookingRulesTests.cs](../../tests/RoomBooking.Domain.Tests/BookingRulesTests.cs), [BookingApiTests.cs](../../tests/RoomBooking.Web.Tests/BookingApiTests.cs) | observed |
| Domain tests | Call `BookingRules.Validate` directly on a fixed future day and assert the error code, and for most rules the exact message. Two cases check the `MinimumGap` constant and how `WithMinimumGap` clamps at the edges of the `DateTime` range | [BookingRulesTests.cs](../../tests/RoomBooking.Domain.Tests/BookingRulesTests.cs) | observed |
| API tests | Each test class instance gets its own `RoomBookingAppFactory`: the real app in memory against a temporary SQLite file, deleted on dispose | [RoomBookingAppFactory.cs](../../tests/RoomBooking.Web.Tests/RoomBookingAppFactory.cs) | observed |

Run the checks from the repository root: `dotnet build`, then `dotnet test`. No
linter, formatter, `.editorconfig` or pre-commit hook is configured; do not assume one.

## Collaboration

| Scope | Rule | Source | Holds |
| ----- | ---- | ------ | ----- |
| Commit subjects | Imperative mood, sentence case, no type prefix, no trailing period (`Add weekly view to the schedule page`) | git history; launch answer Q7 in [answers.json](../../.harness/state/launch/answers.json) | decision |
| Commit scope | One .NET project or concern per plan step, and so per commit | `.claude/skills/dev/references/03-plan.md` (Plan Step 2) | harness rule |
| Branches | `<type>/<slug>` with type `feature`, `fix`, `docs` or `chore` | launch answer Q7; [CLAUDE.md](../../CLAUDE.md) | decision |
| Guarded commands | The assistant proposes and never runs: `git commit`; `git push`, `git merge`, `git rebase`, `git reset`; deleting `src/RoomBooking.Web/roombooking.db`; `dotnet run` | launch answer Q7; [CLAUDE.md](../../CLAUDE.md) | decision (no permission rule in `.claude/settings.json` enforces it) |
| Line endings | Git never converts LF to CRLF on checkout, on any platform and whatever `core.autocrlf` is set to; new text files are committed with LF. Exception: `*.sqlite` files, such as the generated `docs/.og/docs-operational-graph.sqlite`, are binary: no line-ending conversion, no text diff, no merge | [.gitattributes](../../.gitattributes) | configured; `git check-attr eol -- <file>` reports `lf` |

LF checkouts keep the committed harness package working: its scripts split agent
frontmatter on `\n` only (`agentFields` in
`.claude/skills/implementation-harness/scripts/lib/agent-format.mjs`), so a CRLF
checkout makes every canonical agent template fail with `Unsupported agent frontmatter`.
