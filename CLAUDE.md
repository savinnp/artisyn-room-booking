# Room Booking

## Why

Room Booking is a small ASP.NET Core app for booking the meeting rooms of one office:
a one-day schedule page and an HTTP API for the same actions. It is a sample project
for trying the Artisyn implementation harness. The harness gives you one delivery
lifecycle (`/dev`), five specialist agents and a documentation set that stays in
step with the code.

## What: conventions

Read `docs/Engineering Guide/01 Conventions.md` before writing code. Hard stops:

- **Guarded commands — propose, never run:** `git commit`; `git push`, `git merge`,
  `git rebase`, `git reset`; deleting `src/RoomBooking.Web/roombooking.db`;
  `dotnet run`. Give the developer the exact command and wait.
- **Build and test** from the repository root: `dotnet build`, `dotnet test`.
  There is no separate linter or formatter; NuGet is the only package manager.
- **Commit subjects:** imperative, sentence case, no type prefix, no trailing period
  (`Add weekly view to the schedule page`). **Branches:** `<type>/<slug>`, with type
  `feature`, `fix`, `docs` or `chore`.
- **Times** are office-local `DateTime` values without a UTC offset. Never convert
  them, and never accept or emit an offset in the API.
- **Configuration:** the database path comes from `ConnectionStrings:RoomBooking`.
  Add no environment-specific value (path, host, secret) to code; the only literal is
  the local default `Data Source=roombooking.db`, mirrored in `appsettings.json`.
- **Culture:** format dates, times and non-integer numbers (including inline CSS
  values) with `CultureInfo.InvariantCulture`; integers are interpolated directly.

## What: architecture

| Container | Role                                                                      | Stack                                                       | Code                                             |
| --------- | ------------------------------------------------------------------------- | ----------------------------------------------------------- | ------------------------------------------------ |
| Web App   | Schedule page, HTTP API under `/api`, booking rules, data access          | .NET 10, Blazor Web App (Interactive Server), minimal API   | `src/RoomBooking.Web`, `src/RoomBooking.Domain`  |
| Database  | Rooms and bookings, created with four rooms on first start                | SQLite file via EF Core 10 (`EnsureCreated`, no migrations) | `src/RoomBooking.Web/Data/RoomBookingDbContext.cs` |

The browser (over the Blazor circuit) and API clients both call `BookingService`,
which checks `BookingRules` and writes SQLite inside one write transaction.
The active target architecture is linked from `docs/Target Architecture (HLD)/README.md`;
the implemented components are in `docs/System Architecture (LLD)/README.md`.
`docs/README.md` maps the whole docs tree.

## What: NFRs

No non-functional requirement documents exist: no Well-Architected framework was
selected. Planning capacity is in the active version's `System Sizing.md`. Two
constraints shape everyday decisions:

- The overlap and minimum-gap check and the insert run in one SQLite `BEGIN IMMEDIATE`
  transaction; keep them together so two requests cannot create overlapping bookings
  or bookings closer than the minimum gap.
- The schema has no migrations. A data-model change means the developer deletes the
  local database file before running the app.

## How: lifecycle

One lifecycle is installed. `/dev` runs a story end to end; each stage can also run
on its own:

`/dev context` → `/dev ceremony` → `/dev plan` → `/dev implement` → `/dev test` →
`/dev document` → `/dev complete`

| Skill  | Purpose                                                                                    |
| ------ | ------------------------------------------------------------------------------------------ |
| `/dev` | Story from request to documented code: intent, branch, plan, steps, tests, docs, archive   |
| `/implementation-harness` | Harness maintenance: `patch harvest`/`patch apply` for skill and template changes, `reindex-graph` for the docs graph |

How it works: `docs/Engineering Guide/Lifecycles/01 Dev Lifecycle.md`.

## How: agents

Delegate to the owner of the code you touch; do not do a specialist's work inline.

| Component      | Owned paths                                               | Agent          | Responsibilities                                                                    |
| -------------- | --------------------------------------------------------- | -------------- | ----------------------------------------------------------------------------------- |
| Booking rules  | `src/RoomBooking.Domain/`, `tests/RoomBooking.Domain.Tests/` | `@domain-dev`  | Entities, `BookingRules` validation, overlap semantics; no web or EF Core references |
| Web App        | `src/RoomBooking.Web/`, `tests/RoomBooking.Web.Tests/`    | `@web-app`     | Blazor UI, `/api` endpoints, `BookingService`, EF Core/SQLite, host configuration    |
| Architecture   | `docs/Target Architecture (HLD)/`, `docs/System Architecture (LLD)/` (review) | `@architect`   | Read-only reviews, doc-to-code audits, satellite review of non-trivial steps         |
| Documentation  | `docs/`, `README.md`                                       | `@docs-writer` | Writes and updates permanent docs and the terminology registry                      |
| Onboarding     | — (read-only)                                             | `@onboarding`  | Walks a new developer through setup; never runs commands                            |

Tools: `@domain-dev`, `@web-app` and `@docs-writer` read and edit files;
`@architect` also runs shell checks; `@onboarding` only reads.

## How: tracker and integrations

There is no issue tracker. Each story gets a local ID (`DEV-YYYYMMDD-XXXX`) and a
folder `docs/Stories/[DEV-…] <name>/impl/` that holds its intent, plan, report and
metrics; Completion moves it to `docs/Stories/archive/`.

`.mcp.json` declares no MCP servers. To add one, declare it there with environment
references (`${VAR}`), keep the values in your local environment or the untracked
`.claude/settings.local.json`, and restart the session. Never put a credential in a
tracked file, a prompt or a report.

## How: work outside a story

Code often lands in plain chat with no `/dev` run: a fix, a refactor, a component.
Verify it as usual. Then, once the logical change is done (not after every edit),
spawn `@docs-writer` without asking and have it align the docs with the diff: the
container's LLD doc under `docs/System Architecture (LLD)/`, the root `README.md`,
and any Engineering Guide article that names the changed behaviour. Give it the
changed files and your reasoning; it applies the doc principles and terminology
itself. After it writes, index each doc with
`node docs/.og/cli.mjs index --dir . --doc <path>`; report an index failure in one
line and carry on. The developer reviews the doc changes in the same diff as the
code. Typo, formatting and comment-only edits are exempt. Never use `/dev document`
for this: it needs a story that passed Test.
