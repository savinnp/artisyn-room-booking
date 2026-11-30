---
id: 84d46c05
type: Container
title: Database
description: The Database container — one SQLite file holding rooms and bookings, written only by the Web App, created from the EF Core model on first start.
tags: [hld, container, database, sqlite, storage]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:12:00Z }
updated: { by: process:dev-document, at: 2026-11-30T18:49:33Z }
---

# Database

The Database is one SQLite file, `roombooking.db`, on the Web App's machine; it stores
the rooms and the bookings, and only the [Web App](Web%20App.md) reads or writes it.

## Structure

```mermaid
flowchart LR
    WEB["Web App\n(EF Core)"]:::context
    subgraph DB ["Database — SQLite file"]
        ROOMS["Rooms\n4 seeded"]:::required
        BOOK["Bookings\nper room, indexed by room + start"]:::required
        BOOK -->|"belongs to"| ROOMS
    end
    WEB -->|"read, insert, delete\nwrite transaction on create"| DB
    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
```

Implementation detail: [LLD Database](../../../System%20Architecture%20%28LLD%29/Database/00%20Overview.md)
and [Schema](../../../System%20Architecture%20%28LLD%29/Database/Schema.md).

## Primary flows

| Flow | Trigger | Steps | Outcome |
| ---- | ------- | ----- | ------- |
| Create the store | Web App start with no file | Create the file and both tables, insert Oak, Maple, Pine and Cedar | Empty schedule with four rooms |
| Book | Web App create | Take the write lock, look up the room and its bookings that overlap or fall within the minimum gap, insert, commit | One new row, or nothing when rejected |
| Read a day | Page view or API list | Bookings whose start is on that day | Ordered by start, then room |
| Free | Web App delete | Delete one row by id | Row gone |

## Boundary contracts

| Boundary | Exchanged | Guarantees |
| -------- | --------- | ---------- |
| Web App ↔ Database | Rooms (`Id`, `Name`, `Capacity`); bookings (`Id`, `RoomId`, `Title`, `Organizer`, `Start`, `End`) | Each booking references an existing room; times stored as given, without offset; one writer at a time |

## Constraints

- Location comes from `ConnectionStrings:RoomBooking`; locally the file is
  `src/RoomBooking.Web/roombooking.db` and is not committed.
- No migrations: the schema is created from the model only when the file is new, so a
  model change means deleting the file.
- Overlaps and gaps shorter than the minimum gap are prevented by the Web App's write
  transaction, not by a database constraint.
- No backup, replication or second client exists.
