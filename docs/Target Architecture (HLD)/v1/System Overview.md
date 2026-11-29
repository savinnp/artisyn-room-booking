---
id: 77376e1f
type: System Overview
title: System Overview — v1
description: The Room Booking system at container level — who uses it, the Web App and Database containers, how a booking flows between them, the stack and the settled decisions.
tags: [hld, system-overview, c4, containers, room-booking]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:12:00Z }
updated: { by: artisyn-harness/4.2, at: 2026-11-28T17:47:52Z }
---

# System Overview — v1

Room Booking lets the people of one office see a day's meeting-room schedule and book
or free a room, in a browser or over an HTTP API. It is one ASP.NET Core Web App over
one SQLite Database. Version v1 is the system as built and documented at launch
(2026-11-28); no target decision differs from the implementation.

## Containers

```mermaid
flowchart LR
    STAFF(["Office staff\nbrowser"]):::context
    CLIENT(["API client\nscript or tool"]):::context

    subgraph SYS ["Room Booking"]
        direction LR
        WEB["Web App\nASP.NET Core .NET 10\nBlazor Interactive Server UI\n+ minimal HTTP API\n+ booking rules"]:::required
        DB[("Database\nSQLite file roombooking.db\nRooms, Bookings")]:::required
    end

    STAFF -->|"HTTP + SignalR circuit\nview day, book, delete"| WEB
    CLIENT -->|"HTTP JSON /api\nrooms, bookings"| WEB
    WEB -->|"EF Core over Microsoft.Data.Sqlite\nread, insert, delete"| DB

    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
```

| Container | Responsibility | Technology | Doc |
| --------- | -------------- | ---------- | --- |
| Web App | Serves the schedule page and `/api`; enforces the booking rules; owns all reads and writes of the database | .NET 10, ASP.NET Core Blazor Web App (Interactive Server), minimal API, EF Core 10 | [Containers/Web App](Containers/Web%20App.md) |
| Database | Stores rooms and bookings | SQLite file on the Web App's disk, schema from EF Core `EnsureCreated` | [Containers/Database](Containers/Database.md) |

There are no external systems, no identity provider and no background jobs. Actors are
not authenticated: the organizer is a typed name.

## Primary flow — book a room

```mermaid
sequenceDiagram
    actor P as Office staff
    participant W as Web App
    participant D as Database
    P->>W: pick day, room, topic, organizer, start, end
    W->>W: check input
    W->>D: begin write transaction: room exists?, overlapping bookings?
    W->>W: booking rules
    alt valid and free
        W->>D: insert booking, commit
        W-->>P: booked (page) or 201 (API)
    else rule broken
        W-->>P: every broken rule (page) or 400 (API)
    else overlap
        W-->>P: "room is already booked from … to …" (page) or 409 (API)
    end
```

Viewing a day reads the rooms and the bookings that start that day; deleting removes
one booking by id. The browser and the API take the same path inside the Web App
([LLD Web App overview](../../System%20Architecture%20%28LLD%29/Web%20App/00%20Overview.md)).

## Settled decisions

| Decision | Consequence | Source |
| -------- | ----------- | ------ |
| One office, one time zone; times carry no UTC offset | No conversion anywhere; the server clock is the office clock; offsets are rejected by the API | README at commit `936e9d7` ("Assumptions"); [Principles and Patterns](../../System%20Architecture%20%28LLD%29/Web%20App/Principles%20and%20Patterns.md) |
| Booking rules: 09:00–19:00, one day, ≥ 15 minutes, no overlap in a room, back-to-back allowed | Four rooms give at most 160 bookings per day | [Booking Rules](../../System%20Architecture%20%28LLD%29/Web%20App/Booking%20Rules.md) |
| Overlap check and insert in one SQLite write transaction | Two simultaneous requests cannot book the same slot | README at commit `936e9d7`; [Booking Service](../../System%20Architecture%20%28LLD%29/Web%20App/Booking%20Service.md) |
| Schema from `EnsureCreated`, no migrations | A data-model change means deleting the database file | README at commit `936e9d7` |
| Any day can be booked, including weekends and past days | No calendar restrictions | README at commit `936e9d7` |
| No sign-in | Anyone who reaches the app can book and delete | README at commit `936e9d7` |

No non-functional requirement documents exist: no Well-Architected framework was
selected. Capacity planning is in [System Sizing](System%20Sizing.md).
