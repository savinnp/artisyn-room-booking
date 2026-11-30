# Room booking

A small web app for booking meeting rooms in one office.

- The main page shows one day: rooms are columns, time (09:00–19:00) runs down the rows. Use the arrows, **Today** or the date picker to switch days.
- Create a booking by picking a room and entering a topic, the organizer's name, and start and end times. There is no sign-in; the organizer's name is plain text.
- Delete a booking with the **✕** button on it.
- The same actions are available through an HTTP API.

Four rooms (Oak, Maple, Pine, Cedar) are created on first start.

## Requirements

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Nothing else: NuGet packages are restored automatically and the SQLite database file is created on first start.

## Run

From the repository root:

```sh
dotnet run --project src/RoomBooking.Web
```

Then open <http://localhost:5080>.

The database is the file `src/RoomBooking.Web/roombooking.db`. Delete it to start over with an empty schedule.

## Test

From the repository root:

```sh
dotnet test
```

- `tests/RoomBooking.Domain.Tests`: the booking rules.
- `tests/RoomBooking.Web.Tests`: the HTTP API, run in memory with `WebApplicationFactory` against a temporary SQLite file per test.

## Try the 10-minute gap

A new booking must leave at least 10 minutes free before and after any other booking of the same room.

1. Run the app (see [Run](#run)) and open <http://localhost:5080>.
2. Book Oak, 10:00–11:00.
3. Book Oak, 11:05–12:00: the page shows "…bookings of the same room need at least 10 minutes between them." and adds nothing.
4. Book Oak, 11:10–12:00: accepted. Maple, 11:00–12:00 is accepted too (another room).

Through the HTTP API the rejected case returns 409 "Booking conflict" (see the [HTTP API](docs/System%20Architecture%20%28LLD%29/Web%20App/HTTP%20API.md)).

## Assumptions

One time zone with no UTC offsets, any day bookable, no migrations, no sign-in: the
full list is under "Settled decisions" in the [System Overview](docs/Target%20Architecture%20%28HLD%29/v1/System%20Overview.md#settled-decisions).

## Architecture

- Design: [Web App](docs/Target%20Architecture%20%28HLD%29/v1/Containers/Web%20App.md) and [Database](docs/Target%20Architecture%20%28HLD%29/v1/Containers/Database.md) containers, [System Overview](docs/Target%20Architecture%20%28HLD%29/v1/System%20Overview.md) (settled decisions such as one time zone and no migrations).
- Implementation: [Web App components](docs/System%20Architecture%20%28LLD%29/Web%20App/00%20Overview.md) — [booking rules](docs/System%20Architecture%20%28LLD%29/Web%20App/Booking%20Rules.md), [HTTP API](docs/System%20Architecture%20%28LLD%29/Web%20App/HTTP%20API.md) with request and error formats — and the [database schema](docs/System%20Architecture%20%28LLD%29/Database/Schema.md).
- Everything else: [docs/README.md](docs/README.md).

## Your AI teammate

This repository carries a Claude Code harness; `CLAUDE.md` is its entry point.

- `/dev <what you want>` runs a story end to end: intent, branch, plan, implementation, tests, docs, archive ([Dev Lifecycle](docs/Engineering%20Guide/Lifecycles/01%20Dev%20Lifecycle.md)).
- Agents: `@domain-dev` (booking rules), `@web-app` (UI, API, storage), `@architect` (reviews), `@docs-writer` (docs), `@onboarding` (setup help for newcomers).
- Coding rules: [Code Conventions](docs/Engineering%20Guide/01%20Conventions.md).
