---
id: a23d7b45
type: Container
title: Web App
description: The Web App container — one ASP.NET Core process that serves the schedule page and the HTTP API, enforces the booking rules and owns all database access.
tags: [hld, container, web-app, blazor, http-api, booking-rules]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:12:00Z }
updated: { by: process:dev-document, at: 2026-11-30T18:49:33Z }
---

# Web App

The Web App is the system's only application and the only reader and writer of the
[Database](Database.md). It is one ASP.NET Core process: it serves the one-day schedule
page to office staff and an HTTP JSON API to API clients, and applies the booking rules
to every new booking.

## Structure

```mermaid
flowchart LR
    STAFF(["Office staff"]):::context
    CLIENT(["API client"]):::context
    subgraph WEB ["Web App"]
        UI["Schedule page\n(Blazor Interactive Server)"]:::required
        API["HTTP API /api"]:::required
        SVC["Booking service"]:::required
        RULES["Booking rules\n(domain library)"]:::required
    end
    DB[("Database")]:::context
    STAFF -->|"SignalR circuit"| UI
    CLIENT -->|"HTTP JSON"| API
    UI --> SVC
    API --> SVC
    SVC --> RULES
    SVC -->|"EF Core"| DB
    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
```

- The schedule page and the API are two front doors to one booking service; the page
  does not call the API.
- The booking rules live in a separate library with no web or database dependency.
- Implementation detail: [LLD Web App](../../../System%20Architecture%20%28LLD%29/Web%20App/00%20Overview.md).

## Primary flows

| Flow | Trigger | Steps | Outcome |
| ---- | ------- | ----- | ------- |
| View a day | Open `/` or `/?date=yyyy-MM-dd`; `GET /api/bookings?date=` | Read rooms and the bookings that start that day | Grid of rooms × 09:00–19:00, or a JSON list |
| Book a room | Submit the form; `POST /api/bookings` | Check input → write transaction: room exists, bookings of the room that overlap or fall within the minimum gap, booking rules → insert | Booking shown or `201`; otherwise every broken rule, with `409` if one is an overlap or a gap under 10 minutes, else `400` |
| Free a room | ✕ on a booking; `DELETE /api/bookings/{id}` | Delete by id | Booking gone or `204`; unknown id → message or `404` |

The book flow is drawn in the [System Overview](../System%20Overview.md#primary-flow--book-a-room).

## Boundary contracts

| Boundary | Exchanged | Guarantees |
| -------- | --------- | ---------- |
| Browser ↔ Web App | Server-rendered page, then UI events and render diffs over the Blazor circuit | Day is in the URL; every rule message is shown as written |
| API client ↔ Web App | `GET /api/rooms`, `GET /api/bookings?date=`, `POST /api/bookings`, `DELETE /api/bookings/{id}`; JSON bookings `{ id, roomId, title, organizer, start, end }` | Times are office-local without offset (offsets rejected); errors are ProblemDetails with `detail` and an `errors` list ([HTTP API](../../../System%20Architecture%20%28LLD%29/Web%20App/HTTP%20API.md)) |
| Web App ↔ Database | EF Core reads, one insert per booking, delete by id | Overlap and minimum-gap check and insert run in one write transaction |

## Constraints

- Office-local time everywhere; the server runs in the office time zone, so "today" is
  the server's date.
- Booking rules: 09:00–19:00, one day, at least 15 minutes, topic ≤ 200 and organizer
  ≤ 100 characters, no overlap in a room, and a minimum gap of 10 minutes between
  bookings of a room, so a new back-to-back booking is rejected; bookings stored before
  the rule stay
  ([Booking Rules](../../../System%20Architecture%20%28LLD%29/Web%20App/Booking%20Rules.md)).
- No authentication or authorization.
- One process: circuits and the database file live on one machine; there is no
  scale-out. Capacity: [System Sizing](../System%20Sizing.md).
