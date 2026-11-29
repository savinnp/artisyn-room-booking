---
id: a48e54d8
type: Component Design
title: Database — Component Overview
description: The SQLite data store — its two tables, where the file lives, who creates and uses it, and which doc covers the schema.
tags: [lld, database, sqlite, ef-core, storage]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:06:00Z }
updated: { by: artisyn-harness/4.2, at: 2026-11-28T17:40:00Z }
---

# Database — Component Overview

The Database is one SQLite file, `roombooking.db`, holding two tables — `Rooms` and
`Bookings` — whose schema EF Core creates from `RoomBookingDbContext` when the Web App
starts; only the Web App reads or writes it.

## Component view

```mermaid
flowchart LR
    subgraph WEB ["Web App process"]
        SVC["Booking Service"]:::context
        CTX["RoomBookingDbContext\n(EF Core model)"]:::context
        HOST["Program.cs\nEnsureCreatedAsync"]:::context
    end
    subgraph DB ["Database — roombooking.db (SQLite)"]
        ROOMS["Rooms\nId · Name · Capacity\n4 seeded rows"]:::required
        BOOK["Bookings\nId · RoomId · Title · Organizer · Start · End\nindex (RoomId, Start)"]:::required
        BOOK -->|"RoomId → Rooms.Id"| ROOMS
    end
    SVC --> CTX
    HOST -->|"create file, tables, seed"| DB
    CTX -->|"SQL via Microsoft.Data.Sqlite"| ROOMS
    CTX --> BOOK

    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
```

| Component | Responsibility | Doc |
| --------- | -------------- | --- |
| `Rooms` table | The bookable rooms; seeded with Oak, Maple, Pine, Cedar | [Schema](Schema.md) |
| `Bookings` table | One row per booking, linked to its room; indexed by room and start | [Schema](Schema.md) |

## Lifecycle

| Event | What happens | Source |
| ----- | ------------ | ------ |
| First start | `EnsureCreatedAsync` creates the file, both tables, the index and the four rooms | [Program.cs:25-29](../../../src/RoomBooking.Web/Program.cs), [RoomBookingDbContext.cs:19-23](../../../src/RoomBooking.Web/Data/RoomBookingDbContext.cs) |
| Later starts | `EnsureCreatedAsync` finds the schema and changes nothing | [Program.cs:28](../../../src/RoomBooking.Web/Program.cs) |
| Model change | No migrations exist; the file must be deleted so the next start recreates it (deleting it is a guarded step) | [Program.cs:28](../../../src/RoomBooking.Web/Program.cs); README at commit `936e9d7` ("Assumptions") |
| Tests | Each `RoomBookingAppFactory` uses its own temporary file and deletes it on dispose | [RoomBookingAppFactory.cs](../../../tests/RoomBooking.Web.Tests/RoomBookingAppFactory.cs) |

## Key facts

- **Location:** `ConnectionStrings:RoomBooking` (`Data Source=roombooking.db`), a
  relative path resolved against the Web App's content root, so the file is
  `src/RoomBooking.Web/roombooking.db` in local runs. It is ignored by git (`*.db`)
  ([Hosting and Configuration](../Web%20App/Hosting%20and%20Configuration.md)).
- **Single writer per create.** `BookingService.CreateAsync` holds SQLite's write lock
  for its check-then-insert ([Booking Service](../Web%20App/Booking%20Service.md)).
- **No other client.** No tool, job or second application touches the file.
