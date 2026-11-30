---
id: e88fff7e
type: Component Design
title: Web App — Component Overview
description: The components inside the Web App container, what each owns, how a request moves between them, and which doc covers each one.
tags: [lld, web-app, components, blazor, minimal-api, ef-core]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:06:00Z }
updated: { by: process:dev-document, at: 2026-11-30T18:49:33Z }
---

# Web App — Component Overview

The Web App is one ASP.NET Core process (`src/RoomBooking.Web`) that serves the
schedule page and the `/api` endpoints; both reach the database only through
`BookingService`, which checks every new booking with the in-process booking-rules
library (`src/RoomBooking.Domain`).

## Component view

```mermaid
flowchart TB
    U(["Browser\n(Blazor circuit)"]):::context
    C(["API client\n(HTTP JSON)"]):::context

    subgraph WEB ["Web App — src/RoomBooking.Web process"]
        direction TB
        UI["Day Schedule UI\nComponents/Pages/Home.razor"]:::required
        API["HTTP API\nApi/BookingEndpoints.cs"]:::required
        SVC["Booking Service\nBookings/BookingService.cs"]:::required
        RULES["Booking Rules\nsrc/RoomBooking.Domain"]:::required
        DATA["Data access\nData/RoomBookingDbContext.cs"]:::required
        HOST["Hosting and Configuration\nProgram.cs · appsettings.json"]:::required
    end

    DB[("Database\nSQLite roombooking.db")]:::context

    U -->|"SignalR: clicks, form submit"| UI
    C -->|"GET/POST/DELETE /api/*"| API
    UI -->|"GetRooms · GetBookings\nCreate · Delete"| SVC
    API -->|"same calls"| SVC
    SVC -->|"WithMinimumGap(start, end)\nValidate(request, nearby bookings)"| RULES
    SVC -->|"one context per call\n(IDbContextFactory)"| DATA
    DATA -->|"EF Core SQL"| DB
    HOST -.->|"registers services, maps UI and /api,\ncreates the schema"| SVC

    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
```

## Components

| Component | Responsibility | Code | Doc |
| --------- | -------------- | ---- | --- |
| Day Schedule UI | One-day grid of rooms × working hours, day navigation, new-booking form, delete button | [Components/](../../../src/RoomBooking.Web/Components/) | [Day Schedule UI](Day%20Schedule%20UI.md) |
| HTTP API | `/api/rooms` and `/api/bookings` endpoints, input checks, DTO mapping, ProblemDetails errors | [BookingEndpoints.cs](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs) | [HTTP API](HTTP%20API.md) |
| Booking Service | Room and booking operations shared by UI and API; the create transaction | [BookingService.cs](../../../src/RoomBooking.Web/Bookings/BookingService.cs) | [Booking Service](Booking%20Service.md) |
| Booking Rules | Entities and the rules every new booking must pass; no web or database dependency | [src/RoomBooking.Domain](../../../src/RoomBooking.Domain/) | [Booking Rules](Booking%20Rules.md) |
| Data access | EF Core model of the Database container: tables, lengths, index, seed rooms | [RoomBookingDbContext.cs](../../../src/RoomBooking.Web/Data/RoomBookingDbContext.cs) | [Database schema](../Database/Schema.md) |
| Hosting and Configuration | Service registration, schema creation at startup, error pipeline, connection string | [Program.cs](../../../src/RoomBooking.Web/Program.cs) | [Hosting and Configuration](Hosting%20and%20Configuration.md) |

Shared rules that several components follow (office-local time, invariant culture,
error shape, one context per operation) are in [Principles and Patterns](Principles%20and%20Patterns.md).

## Key decisions in the implementation

- **One process, two front doors.** The UI calls `BookingService` in process over the
  Blazor Interactive Server circuit; it does not call the HTTP API
  ([Home.razor:3](../../../src/RoomBooking.Web/Components/Pages/Home.razor)).
- **Rules outside the web project.** `BookingRules` lives in a library with no package
  references, so the rules have no access to HTTP or EF Core
  ([RoomBooking.Domain.csproj](../../../src/RoomBooking.Domain/RoomBooking.Domain.csproj)).
- **Short-lived contexts.** Every service call creates and disposes its own
  `RoomBookingDbContext` through `IDbContextFactory`
  ([Program.cs:15-20](../../../src/RoomBooking.Web/Program.cs),
  [BookingService.cs:14](../../../src/RoomBooking.Web/Bookings/BookingService.cs)).
- **Schema from the model.** `EnsureCreatedAsync` builds the SQLite schema at startup;
  there are no migrations ([Program.cs:26-29](../../../src/RoomBooking.Web/Program.cs)).

## Request path

A create request crosses the components in this order; the UI path is identical from
`BookingService` on.

```mermaid
sequenceDiagram
    participant C as API client
    participant A as HTTP API
    participant S as Booking Service
    participant R as Booking Rules
    participant D as SQLite
    C->>A: POST /api/bookings {roomId,title,organizer,start,end}
    A->>A: required fields, no UTC offset
    A->>S: CreateAsync(BookingRequest)
    S->>D: BEGIN (write lock), room exists?
    S->>R: WithMinimumGap(start, end)
    R-->>S: window (start − 10 min, end + 10 min)
    S->>D: same-room bookings that intersect the window
    S->>R: Validate(request, nearby bookings)
    alt no errors
        S->>D: INSERT booking, COMMIT
        S-->>A: Booking
        A-->>C: 201 BookingDto
    else rule broken, overlap or minimum gap broken
        S-->>A: errors (transaction rolled back on dispose)
        A-->>C: 400 or 409 ProblemDetails
    end
```
