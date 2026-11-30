---
id: 1483b877
type: Component Design
title: Database Schema
description: The Rooms and Bookings tables as EF Core maps them in RoomBookingDbContext — columns, lengths, key, index, seed data and how they are queried.
tags: [lld, database, schema, sqlite, ef-core, seed-data]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:06:00Z }
updated: { by: process:dev-document, at: 2026-11-30T18:49:33Z }
---

# Database Schema

`RoomBookingDbContext` maps the domain's `Room` and `Booking` entities to two SQLite
tables, `Rooms` and `Bookings`, with a foreign key from each booking to its room and
an index on `(RoomId, Start)`. Part of the [Database](00%20Overview.md) container;
the model code lives in the Web App
([RoomBookingDbContext.cs](../../../src/RoomBooking.Web/Data/RoomBookingDbContext.cs)).

## Entity relationship

```mermaid
erDiagram
    Rooms ||--o{ Bookings : "RoomId"
    Rooms {
        int Id PK
        string Name "required, max 100"
        int Capacity "seats"
    }
    Bookings {
        int Id PK
        int RoomId FK
        string Title "required, max 200 (the topic)"
        string Organizer "required, max 100"
        datetime Start "office-local, no offset"
        datetime End "office-local, exclusive"
    }
```

## Mapping

| Element | Mapping | Source |
| ------- | ------- | ------ |
| Tables | `DbSet<Room> Rooms`, `DbSet<Booking> Bookings`; EF Core names the tables after the sets | [RoomBookingDbContext.cs:8-10](../../../src/RoomBooking.Web/Data/RoomBookingDbContext.cs) |
| Keys | `Id` on each entity, by EF Core convention | [Room.cs](../../../src/RoomBooking.Domain/Room.cs), [Booking.cs](../../../src/RoomBooking.Domain/Booking.cs) |
| `Rooms.Name` | Required (`required` property), max length 100 | [RoomBookingDbContext.cs:16](../../../src/RoomBooking.Web/Data/RoomBookingDbContext.cs) |
| `Bookings.Title`, `Bookings.Organizer` | Required; max lengths `BookingRules.TitleMaxLength` (200) and `OrganizerMaxLength` (100) | [RoomBookingDbContext.cs:28-29](../../../src/RoomBooking.Web/Data/RoomBookingDbContext.cs) |
| Relationship | `HasOne<Room>().WithMany().HasForeignKey(b => b.RoomId)`; no navigation properties | [RoomBookingDbContext.cs:30](../../../src/RoomBooking.Web/Data/RoomBookingDbContext.cs) |
| Index | `(RoomId, Start)` | [RoomBookingDbContext.cs:31](../../../src/RoomBooking.Web/Data/RoomBookingDbContext.cs) |

## Seed data

`HasData` inserts four rooms when the schema is created
([RoomBookingDbContext.cs:18-23](../../../src/RoomBooking.Web/Data/RoomBookingDbContext.cs)):

| Id | Name | Capacity |
| -- | ---- | -------- |
| 1 | Oak | 4 |
| 2 | Maple | 6 |
| 3 | Pine | 10 |
| 4 | Cedar | 16 |

## Queries the Web App runs

| Query | Shape | Index available | Source |
| ----- | ----- | ---- | ------ |
| List rooms | all `Rooms` ordered by `Id` | primary key | [BookingService.cs:19](../../../src/RoomBooking.Web/Bookings/BookingService.cs) |
| Bookings of a day | `Start >= day AND Start < next day`, ordered by `Start`, `RoomId` | none leads with `Start`; the only secondary index is `(RoomId, Start)` | [BookingService.cs:29-32](../../../src/RoomBooking.Web/Bookings/BookingService.cs) |
| Room exists | `Rooms.Any(Id = RoomId)` | primary key | [BookingService.cs:45](../../../src/RoomBooking.Web/Bookings/BookingService.cs) |
| Possible conflicts (overlap or within the minimum gap) | `RoomId = r AND Start < windowEnd AND windowStart < End`, where `(windowStart, windowEnd)` = `BookingRules.WithMinimumGap(start, end)`, the request widened by 10 minutes on both sides, sent as two parameters | `(RoomId, Start)` | [BookingService.cs:52-55](../../../src/RoomBooking.Web/Bookings/BookingService.cs) |
| Insert booking | one row, then commit | — | [BookingService.cs:71-73](../../../src/RoomBooking.Web/Bookings/BookingService.cs) |
| Delete booking | `DELETE WHERE Id = id` (`ExecuteDeleteAsync`) | primary key | [BookingService.cs:82](../../../src/RoomBooking.Web/Bookings/BookingService.cs) |

## Constraints

- **No migrations.** The schema exists only as the EF Core model plus
  `EnsureCreatedAsync`; an existing file is never altered.
- **No uniqueness on time slots.** Overlaps and gaps shorter than the minimum gap are
  prevented by the create transaction and `BookingRules`, not by a database constraint.
- **Times are stored as given**, without conversion or offset.
- Owner: `@web-app`.
