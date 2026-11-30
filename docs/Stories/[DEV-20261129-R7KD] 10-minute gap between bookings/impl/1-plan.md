---
id: 6446ec40
type: Implementation Plan
title: DEV-20261129-R7KD 10-minute gap between bookings - Plan
description: How the 10-minute gap between bookings of the same room is built - one window helper shared by the booking rule and the service pre-filter, a new conflict code, tests before behaviour.
tags: [story, plan, booking-rules, booking-service, gap]
generated: { by: process:dev-plan, at: 2026-11-29T21:14:27Z }
updated: { by: process:dev-plan, at: 2026-11-29T21:40:00Z }
---

# DEV-20261129-R7KD: 10-minute gap between bookings — Plan

| Field   | Value                      |
| ------- | -------------------------- |
| Story   | DEV-20261129-R7KD          |
| Intent  | [0-intent.md](0-intent.md) |
| Branch  | `feature/booking-gap`      |
| Created | 2026-11-29                 |

## Solution

`BookingRules` gets a `MinimumGap` constant (10 minutes) and one helper, `WithMinimumGap`,
that widens a booking's interval by the gap on both sides. Both overlap spots use that
helper: `Validate` checks the widened interval against same-room bookings, and
`BookingService.CreateAsync` uses it as its database pre-filter, so the two cannot drift
apart. A booking exactly 10 minutes away only touches the widened interval, and touching is
not an overlap, so it stays allowed. Everything stays in the Web App container (the domain
library and `BookingService`); the Database container keeps its schema, its `(RoomId, Start)`
index and the shape of its query. Reused as is: `Overlaps`, the `BEGIN IMMEDIATE`
transaction, the 409 mapping through `CreateBookingResult.IsConflict`, the schedule page's
error list. The story changes two settled HLD v1 decisions ("back-to-back allowed", "at most
160 bookings per day"), authorised by the developer: RF-001 in `2-report.md`.

```mermaid
flowchart LR
    REQ["New booking\nStart–End"]:::existing
    GAP["BookingRules.WithMinimumGap\nStart − 10 min … End + 10 min"]:::changed
    SVC["BookingService.CreateAsync\npre-filter: same room,\nintersects the widened interval"]:::changed
    VAL["BookingRules.Validate\n1 overlap → Overlap\n2 else within gap → GapTooShort"]:::changed
    DB[("SQLite\ninside BEGIN IMMEDIATE")]:::existing
    OUT["IsConflict: Overlap or GapTooShort\n→ API 409, page shows the message"]:::changed
    REQ --> GAP
    GAP --> SVC
    GAP --> VAL
    SVC -->|"query"| DB
    SVC -->|"nearby bookings"| VAL
    VAL --> OUT
    classDef changed fill:#176B54,stroke:#104D3C,color:#fff
    classDef existing fill:#2C3E50,stroke:#1A252F,color:#fff
```

Decisions taken while planning:

- **New code `GapTooShort`, not `Overlap`.** "Overlap" keeps meaning two intervals that
  intersect (Terminology), and a real overlap keeps today's message (intent, answer 3).
  `IsConflict` covers both codes, so the API answers 409 for both.
- **Gap message:** `The room is booked from {start} to {end} ("{topic}"); bookings of the same
  room need at least 10 minutes between them.` It names the conflicting booking and explains
  the gap; times and the minute count are formatted with `CultureInfo.InvariantCulture`.
- **One conflict error at most, overlap first.** The gap check runs only when no booking
  overlaps; it reports the earliest same-room booking inside the widened interval, the same
  way the overlap check picks its booking today.
- **`WithMinimumGap` clamps to `DateTime.MinValue` / `DateTime.MaxValue`.** It is safe for any
  `DateTime`, including unvalidated input at the edges of the range. `CreateAsync` queries
  before it validates, so without the clamp an API request starting at `0001-01-01T00:00:00`
  would return 500 instead of today's 400, and the schedule page (`/?date=0001-01-01`, start
  00:00) would throw inside the Blazor circuit. Clamping cuts off only times no stored
  booking can have, so the query returns the same rows.
- **Tests second, not first.** The new cases need `MinimumGap`, `GapTooShort` and
  `WithMinimumGap` to compile. Step 1 adds those without changing any behaviour, so the test
  steps' cases fail on their assertions, not on the build. Domain and API tests are separate
  steps: one project and one owner each.
- **The rule (Step 4) and the service (Step 5) are committed separately,** so AC-6's "rule
  only" run can be repeated on the Step 4 commit.
- **Docs are the Document stage's job, not a plan step.** Planned there (intent, answers 1-2;
  HLD rows authorised by RF-001):
  - Terminology: new "gap" term; back-to-back is no longer allowed for new bookings.
  - LLD Booking Rules: new rule row, `GapTooShort` ("Ten codes" → eleven), `MinimumGap` and
    `WithMinimumGap` in Contracts, the Overlap contract's back-to-back sentence, test count
    (27 today).
  - LLD Booking Service: pre-filter, `IsConflict`, create-flow diagram.
  - LLD HTTP API: 409 for an overlap or a gap; test count (21 today).
  - LLD Database Schema: the "Possible overlaps" query row.
  - LLD Web App Overview: `Validate(request, overlapping)` and the request-path diagram.
  - LLD Principles and Patterns: the validation flow, "Layered validation" and "Limits in one
    place" (`MinimumGap` feeds the rule and the pre-filter).
  - HLD v1 System Overview: book sequence (pre-filter and the 409 branch), the rules row
    (back-to-back, 160 → 96 a day) and the transaction row.
  - HLD v1 Web App container: the rules constraint.
  - HLD v1 Database container: the "Book" flow and the overlap constraint.
  - HLD v1 System Sizing: summary ("a quarter"), a new "Minimum gap" input, room capacity per
    room ⌊(600 + 10) ÷ (15 + 10)⌋ = 24, so 96 a day and 40 ÷ 96 ≈ 42 %, +24 per added room,
    "at most 160 rows" → 96.
  - Engineering Guide Conventions: "Limits", "HTTP errors" (409) and "Data access" rows.

## Acceptance Criteria

- [ ] `AC-1` — Same room, existing 10:00–11:00 ("Standup"): `POST /api/bookings` for 11:00–12:00,
      11:05–12:00 and 09:00–09:55 each returns 409 "Booking conflict" with `detail` =
      `The room is booked from 10:00 to 11:00 ("Standup"); bookings of the same room need at
      least 10 minutes between them.`, and `GET /api/bookings` still lists one booking
      (`dotnet test tests/RoomBooking.Web.Tests`)
- [ ] `AC-2` — Same room, existing 10:00–11:00: 11:10–12:00 and 09:00–09:50 each return 201
      (`dotnet test tests/RoomBooking.Web.Tests`)
- [ ] `AC-3` — Another room: 11:00–12:00 in room 2 next to room 1's 10:00–11:00 returns 201
      (`dotnet test tests/RoomBooking.Web.Tests`)
- [ ] `AC-4` — A real overlap keeps today's message: 10:30–11:30 against 10:00–11:00 returns 409
      with `The room is already booked from 10:00 to 11:00 ("Standup").` (existing test
      `Overlapping_booking_in_the_same_room_returns_409` passes unchanged)
- [ ] `AC-5` — Booking rules: `BookingRules.MinimumGap` is 10 minutes and sits next to
      `MinimumDuration`; `Validate` returns exactly one `GapTooShort` error for the three
      rejected cases of AC-1, with the message naming the test helper's fixed topic
      (`… ("Existing meeting"); bookings of the same room need at least 10 minutes between
      them.`), none for AC-2 and AC-3, and only `Overlap` when a request both overlaps one
      booking and is within the gap of another; the working-hours boundary cases 09:00–09:30
      and 18:30–19:00 still pass (`dotnet test tests/RoomBooking.Domain.Tests`)
- [ ] `AC-6` — The pre-filter matters: after Step 4 (only `BookingRules` changed) the API case
      11:05–12:00 still returns 201 and its test fails; after Step 5 it passes. Evidence: the
      recorded Step 4 and Step 5 test runs; repeatable by running
      `dotnet test tests/RoomBooking.Web.Tests` on the Step 4 commit (for example in a temporary
      `git worktree`)
- [ ] `AC-7` — Check and insert stay in one transaction: in `BookingService.CreateAsync` the
      pre-filter query runs after `BeginTransactionAsync` and before `SaveChangesAsync` /
      `CommitAsync` (code inspection), and `Concurrent_requests_for_the_same_slot_book_it_only_once`
      passes
- [ ] `AC-8` — Edge of the date range: `POST /api/bookings` with 0001-01-01T00:00:00–01:00:00 and
      with 9999-12-31T18:00:00–23:59:00 each returns 400 (working hours), not 500
      (`dotnet test tests/RoomBooking.Web.Tests`); `WithMinimumGap` returns the range bounds
      instead of throwing (`dotnet test tests/RoomBooking.Domain.Tests`)
- [ ] `AC-9` — No schema, data or configuration change: `git diff main --stat` shows nothing under
      `src/RoomBooking.Web/Data/`, no `appsettings*.json` change, and `GetBookingsAsync` /
      `DeleteAsync` unchanged, so stored back-to-back bookings stay listed and deletable
- [ ] `AC-10` — Schedule page: with Oak booked 10:00–11:00, booking Oak 11:05–12:00 shows the gap
      message in the error list and adds nothing; the grid looks as before. Needs the app
      running (`dotnet run` is guarded: the developer starts it)

## Steps

### Step 1 — Domain: gap contract (`MinimumGap`, `GapTooShort`, `WithMinimumGap`)

Owner: `@domain-dev`. No behaviour change; `Validate` is not touched.

**Changes:**

- `src/RoomBooking.Domain/BookingRules.cs` — `public static readonly TimeSpan MinimumGap =
  TimeSpan.FromMinutes(10);` right after `MinimumDuration`; `public static (DateTime Start,
  DateTime End) WithMinimumGap(DateTime start, DateTime end)` returning the interval widened by
  `MinimumGap` on both sides, clamped to `DateTime.MinValue` / `DateTime.MaxValue`. Write the
  bound checks so they cannot overflow (`start - DateTime.MinValue < MinimumGap`,
  `DateTime.MaxValue - end < MinimumGap`), never `start - MinimumGap < DateTime.MinValue`. XML
  `<summary>`: safe for any `DateTime`, including unvalidated input at the edges of the range
- `src/RoomBooking.Domain/BookingError.cs` — `GapTooShort` right after `Overlap`, with a
  `<summary>`: another booking of the same room is less than `MinimumGap` away

**Verification:**

> Run: `dotnet build`
> Expected: build succeeded, 0 errors
>
> Run: `dotnet test`
> Expected: all existing cases pass, same count as on `main` (no behaviour change)

### Step 2 — Tests: domain gap cases (AC-4, AC-5, AC-8)

Depends on Step 1. Owner: `@domain-dev`. Type: unit tests, xUnit, existing helpers
(`Request`, `Existing`).

**Changes:**

- `tests/RoomBooking.Domain.Tests/BookingRulesTests.cs` — replace `Back_to_back_bookings_are_allowed`
  with:
  - `Booking_less_than_10_minutes_from_another_in_the_same_room_is_rejected` — theory 11:00–12:00,
    11:05–12:00, 09:00–09:55 against 10:00–11:00: one `GapTooShort` error, exact message with
    the topic "Existing meeting" (AC-5)
  - `Booking_10_minutes_from_another_in_the_same_room_is_allowed` — theory 11:10–12:00,
    09:00–09:50 (AC-5)
  - `Booking_next_to_another_in_another_room_is_allowed` — 11:00–12:00 in the other room (AC-5)
  - `Overlap_is_reported_instead_of_the_gap` — existing 10:00–11:00 and 11:30–12:00, request
    10:30–11:25: one `Overlap` error with today's message (AC-4, AC-5)
  - `Minimum_gap_is_10_minutes` (AC-5)
  - `Gap_window_is_clamped_to_the_date_range` — `WithMinimumGap` at `DateTime.MinValue` and near
    `DateTime.MaxValue` returns the bounds instead of throwing (AC-8)

**Verification:**

> Run: `dotnet test tests/RoomBooking.Domain.Tests`
> Expected: the suite runs. Red for the expected reason: the 3 "is_rejected" cases (`Validate`
> returns no error). Green: every other new case and every existing case. Recorded as an
> acceptance check, source self.

### Step 3 — Tests: API gap cases (AC-1, AC-2, AC-3, AC-6, AC-8)

Depends on Step 1. Owner: `@web-app`. Type: in-memory API tests through
`RoomBookingAppFactory`, xUnit, existing helpers (`NewBooking`, `CreateAsync`, `PostAsync`,
`ReadProblemAsync`, `GetBookingsAsync`).

**Changes:**

- `tests/RoomBooking.Web.Tests/BookingApiTests.cs` — add:
  - `Booking_less_than_10_minutes_from_another_in_the_same_room_returns_409` — theory 11:00–12:00,
    11:05–12:00, 09:00–09:55 after creating 10:00–11:00 "Standup": 409, exact `detail`, one
    booking listed (AC-1, AC-6)
  - `Booking_10_minutes_from_another_in_the_same_room_returns_201` — theory 11:10–12:00,
    09:00–09:50 (AC-2)
  - `Booking_next_to_another_in_another_room_returns_201` (AC-3)
  - `Booking_at_the_edge_of_the_date_range_returns_400` — theory 0001-01-01T00:00:00–01:00:00 and
    9999-12-31T18:00:00–23:59:00 (AC-8)

**Verification:**

> Run: `dotnet test tests/RoomBooking.Web.Tests`
> Expected: the suite runs. Red for the expected reason: the 3 "returns_409" cases (201 instead
> of 409). Green: every other new case (they guard today's behaviour) and every existing case.
> Recorded as an acceptance check, source self.

### Step 4 — Domain: the gap rule in `Validate`

Depends on Steps 2 and 3. Owner: `@domain-dev`.

**Changes:**

- `src/RoomBooking.Domain/BookingRules.cs` — in `Validate`, when no same-room booking overlaps,
  find the earliest same-room booking that overlaps `WithMinimumGap(request.Start, request.End)`
  and add `GapTooShort` with the gap message (invariant formatting, minutes from `MinimumGap`).
  The overlap branch and its message stay as they are. Update the `existingBookings`
  `<param>`: the caller must pass every same-room booking that intersects
  `WithMinimumGap(request.Start, request.End)`; bookings of other rooms are ignored, so it may
  pass more.

**Verification:**

> Run: `dotnet test tests/RoomBooking.Domain.Tests`
> Expected: all cases pass, including Step 2's
>
> Run: `dotnet test tests/RoomBooking.Web.Tests`
> Expected: the 3 API "returns_409" cases still fail with 201: the pre-filter does not fetch the
> 10:00–11:00 booking yet. Everything else passes. This run is AC-6's "rule only" evidence,
> recorded as an acceptance check, source self.

### Step 5 — Web: pre-filter and 409 in `BookingService`

Depends on Step 4. Owner: `@web-app`.

**Changes:**

- `src/RoomBooking.Web/Bookings/BookingService.cs` — `CreateBookingResult.IsConflict` is true for
  `Overlap` or `GapTooShort`; in `CreateAsync` the pre-filter takes
  `var (windowStart, windowEnd) = BookingRules.WithMinimumGap(request.Start, request.End);` and
  keeps `b.RoomId == request.RoomId && b.Start < windowEnd && windowStart < b.End`; the
  variable says "overlapping or within the gap", and the comment on the transaction mentions
  the gap as well as overlaps. The transaction, the room check, the insert and the commit stay
  where they are.

**Verification:**

> Run: `dotnet build`
> Expected: build succeeded, 0 errors
>
> Run: `dotnet test`
> Expected: every case passes in both projects, including the concurrency test (AC-1 to AC-8)
>
> Inspect: `git diff main -- src/RoomBooking.Web/Bookings/BookingService.cs` — the query is still
> between `BeginTransactionAsync` and `CommitAsync` (AC-7); `git diff main --stat` touches no
> `Data/` or `appsettings*.json` file (AC-9)

Run required verification before dependent steps; AC-10 is checked in the Test stage once the
developer starts the app.
