---
id: 69a8fc9c
type: Component Design
title: Booking Service
description: BookingService, the one place the UI and the HTTP API read and change rooms and bookings, including the write transaction that keeps new bookings from overlapping or breaking the minimum gap.
tags: [lld, web-app, booking-service, ef-core, transactions, concurrency, minimum-gap]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:06:00Z }
updated: { by: process:dev-document, at: 2026-11-30T18:49:33Z }
---

# Booking Service

`BookingService` is the only way the Day Schedule UI and the HTTP API reach
`RoomBookingDbContext`: both call its four methods, and its create method checks for
overlaps and the minimum gap and inserts inside one SQLite write transaction. The only
other context is the one `Program.cs` creates at startup for `EnsureCreatedAsync`. Part
of the [Web App](00%20Overview.md) container.

## Structure

```mermaid
flowchart LR
    UI["Day Schedule UI"]:::context
    API["HTTP API"]:::context
    S["BookingService\n(scoped)"]:::required
    F["IDbContextFactory&lt;RoomBookingDbContext&gt;"]:::required
    R["BookingRules\nWithMinimumGap · Validate"]:::context
    DB[("SQLite")]:::context

    UI --> S
    API --> S
    S -->|"CreateDbContextAsync per call"| F
    F --> DB
    S -->|"CreateAsync only"| R

    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
```

- Registered as scoped in [Program.cs:21](../../../src/RoomBooking.Web/Program.cs);
  takes the context factory through its primary constructor
  ([BookingService.cs:14](../../../src/RoomBooking.Web/Bookings/BookingService.cs)).
- Each method creates its own context and disposes it before returning, so no tracked
  state survives between calls, including across a Blazor circuit's lifetime.
- `CreateBookingResult(Booking?, Errors)` carries either the created booking or the
  errors; `IsConflict` is true when any error has code `Overlap` or `GapTooShort`
  ([BookingService.cs:7-11](../../../src/RoomBooking.Web/Bookings/BookingService.cs)).

## Operations

| Method | Reads / writes | Result | Source |
| ------ | -------------- | ------ | ------ |
| `GetRoomsAsync` | All rooms, no tracking, ordered by `Id` | `IReadOnlyList<Room>` | [BookingService.cs:16-20](../../../src/RoomBooking.Web/Bookings/BookingService.cs) |
| `GetBookingsAsync(DateOnly date)` | Bookings with `date 00:00 ≤ Start < next day 00:00`, no tracking, ordered by `Start` then `RoomId` | `IReadOnlyList<Booking>` | [BookingService.cs:22-33](../../../src/RoomBooking.Web/Bookings/BookingService.cs) |
| `CreateAsync(BookingRequest)` | Transaction; room exists?; same-room bookings that intersect the request widened by the minimum gap; validate; insert | `CreateBookingResult` | [BookingService.cs:35-76](../../../src/RoomBooking.Web/Bookings/BookingService.cs) |
| `DeleteAsync(int id)` | `ExecuteDeleteAsync` by id, no load first | `true` if a row was deleted | [BookingService.cs:78-83](../../../src/RoomBooking.Web/Bookings/BookingService.cs) |

Every method takes a `CancellationToken` (default `default`) and passes it to EF Core.

## Create flow

```mermaid
sequenceDiagram
    participant Caller as UI or HTTP API
    participant S as BookingService
    participant DB as SQLite
    participant R as BookingRules
    Caller->>S: CreateAsync(request)
    S->>DB: BeginTransactionAsync (write lock taken up front)
    S->>DB: Rooms.AnyAsync(Id == RoomId)
    Note over S: missing room adds UnknownRoom error
    S->>R: WithMinimumGap(request.Start, request.End)
    R-->>S: (windowStart, windowEnd)
    S->>DB: Bookings where RoomId == request.RoomId and Start < windowEnd and windowStart < End
    S->>R: Validate(request, nearbyBookings)
    alt any error
        S-->>Caller: CreateBookingResult(null, errors)
        Note over S,DB: transaction disposed without commit
    else valid
        S->>DB: INSERT (Title and Organizer trimmed), SaveChangesAsync
        S->>DB: CommitAsync
        S-->>Caller: CreateBookingResult(booking, [])
    end
```

- The SQL filter loads only same-room bookings that intersect the request widened by
  the minimum gap on both sides. The window comes from
  [`BookingRules.WithMinimumGap`](Booking%20Rules.md#contracts), the same helper
  `Validate` uses; it is computed before the query, so EF Core sends it as two SQL
  parameters. `Validate` repeats the overlap and gap tests on that list and also runs
  the text and time rules
  ([BookingService.cs:50-57](../../../src/RoomBooking.Web/Bookings/BookingService.cs)).
- An unknown room is reported together with any rule errors, not instead of them.
- The stored `Title` and `Organizer` are trimmed; `Start` and `End` are stored as
  given ([BookingService.cs:63-70](../../../src/RoomBooking.Web/Bookings/BookingService.cs)).

## Constraints

- **No overlap or too-short gap under concurrency.** `BeginTransactionAsync` opens the
  SQLite transaction with the write lock taken up front (`BEGIN IMMEDIATE`, as the
  comment at
  [BookingService.cs:39-41](../../../src/RoomBooking.Web/Bookings/BookingService.cs)
  states), so the overlap and minimum-gap check and the insert run as one unit. The API
  test `Concurrent_requests_for_the_same_slot_book_it_only_once` sends ten parallel
  creates for one slot and gets one 201 and nine 409
  ([BookingApiTests.cs:271-280](../../../tests/RoomBooking.Web.Tests/BookingApiTests.cs));
  the gap check runs under the same lock.
- **Delete is idempotent in effect.** Deleting a missing id returns `false`; callers
  turn it into 404 (API) or an "already deleted" message (UI).
- **Day query by start.** A booking is listed on the day it starts; the rules forbid
  multi-day bookings, so it is also the day it ends.
- Shared rules for contexts, errors and time: [Principles and Patterns](Principles%20and%20Patterns.md).
- Owner: `@web-app`.
