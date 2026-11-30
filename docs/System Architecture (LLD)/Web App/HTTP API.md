---
id: 36c547cf
type: Component Design
title: HTTP API
description: The four /api endpoints, their request and response shapes, input checks and ProblemDetails errors, and how they map to BookingService.
tags: [lld, web-app, http-api, minimal-api, problem-details, json]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:06:00Z }
updated: { by: process:dev-document, at: 2026-11-30T18:49:33Z }
---

# HTTP API

The HTTP API is a minimal-API route group under `/api` that maps four endpoints onto
`BookingService`; it checks request shape itself, leaves booking rules to
`BookingRules`, and returns every error as ProblemDetails. Part of the
[Web App](00%20Overview.md) container.

## Structure

```mermaid
flowchart LR
    C(["API client"]):::context
    G["MapGroup('/api')\nBookingEndpoints.MapBookingApi"]:::required
    H1["GetRoomsAsync"]:::required
    H2["GetBookingsAsync\nparse date"]:::required
    H3["CreateBookingAsync\nrequired fields, no offset"]:::required
    H4["DeleteBookingAsync"]:::required
    P["Problem(status, title, messages)"]:::required
    S["BookingService"]:::context

    C --> G --> H1 & H2 & H3 & H4
    H1 & H2 & H3 & H4 --> S
    H2 & H3 & H4 -->|"on error"| P

    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
```

`app.MapBookingApi()` in [Program.cs:44](../../../src/RoomBooking.Web/Program.cs) maps
the API; the group is mapped in
[BookingEndpoints.cs:16-24](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs). The
handlers are private static methods at
[BookingEndpoints.cs:26-90](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs); they
receive `BookingService` and the request `CancellationToken` by injection.

## Endpoints

| Method and path | Input | Success | Errors | Source |
| --------------- | ----- | ------- | ------ | ------ |
| `GET /api/rooms` | — | `200` `[{ id, name, capacity }]` ordered by id | — | [BookingEndpoints.cs:26-30](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs) |
| `GET /api/bookings?date=yyyy-MM-dd` | `date` parsed with `DateOnly.TryParseExact`, invariant culture | `200` bookings that start that day, ordered by start then room | `400` "Invalid date" when `date` is missing or not `yyyy-MM-dd` | [BookingEndpoints.cs:32-42](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs) |
| `POST /api/bookings` | JSON `CreateBookingDto` | `201` the created `BookingDto` (no `Location` header) | `400` "Invalid booking" (missing field, UTC offset, broken rule, unknown room); `409` "Booking conflict" (overlap, or less than the minimum gap from another booking of the same room) | [BookingEndpoints.cs:44-70](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs) |
| `DELETE /api/bookings/{id:int}` | `id` route value | `204` | `404` "Booking not found" | [BookingEndpoints.cs:72-77](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs) |

## Contracts

| Type | Fields | Notes | Source |
| ---- | ------ | ----- | ------ |
| `RoomDto` | `Id`, `Name`, `Capacity` | camelCase JSON | [BookingEndpoints.cs:7](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs) |
| `BookingDto` | `Id`, `RoomId`, `Title`, `Organizer`, `Start`, `End` | times serialize without offset, e.g. `2030-01-15T10:00:00` | [BookingEndpoints.cs:9](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs) |
| `CreateBookingDto` | `RoomId?`, `Title?`, `Organizer?`, `Start?`, `End?` | all nullable so a missing field gets its own message | [BookingEndpoints.cs:11-12](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs) |
| ProblemDetails | `status`, `title`, `detail`, `errors` | `detail` joins all messages with spaces; `errors` lists them | [BookingEndpoints.cs:94-100](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs) |

## Create flow

```mermaid
sequenceDiagram
    participant C as API client
    participant E as Create handler
    participant S as BookingService
    C->>E: POST /api/bookings
    E->>E: roomId null? start/end null? Kind != Unspecified?
    alt input errors
        E-->>C: 400 "Invalid booking", one message per problem
    else input complete
        E->>S: CreateAsync(new BookingRequest(...))
        alt Booking returned
            E-->>C: 201 BookingDto
        else errors contain Overlap or GapTooShort
            E-->>C: 409 "Booking conflict", all messages
        else other errors
            E-->>C: 400 "Invalid booking", all messages
        end
    end
```

- Missing `title` or `organizer` is passed on as an empty string, so `BookingRules`
  reports it ([BookingEndpoints.cs:58](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs)).
- A time with `Z` or `+03:00` binds with `Kind` `Utc` or `Local`; the endpoint rejects
  it rather than let it move to another clock
  ([BookingEndpoints.cs:79-90](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs)).
- When any error is a conflict (`Overlap` or `GapTooShort`) the status is 409, even if
  other errors come with it; `detail` and `errors` still carry every message
  ([BookingService.cs:10](../../../src/RoomBooking.Web/Bookings/BookingService.cs),
  [BookingEndpoints.cs:66-69](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs)).
- A body that is not valid JSON gets `400` with `application/problem+json`; the test
  `Malformed_json_returns_400_problem` checks this in the Development environment.
  Outside Development the binding failure is a bodiless 400 that the `/api`
  status-code pages give a ProblemDetails body
  ([Program.cs:36-38](../../../src/RoomBooking.Web/Program.cs)); that path is
  configured, not covered by a test.

## Constraints

- No authentication or authorization; `organizer` is free text.
- No versioning, paging or filtering beyond `date`.
- Behavior is covered by 31 test cases in
  [BookingApiTests.cs](../../../tests/RoomBooking.Web.Tests/BookingApiTests.cs), run
  in memory through `WebApplicationFactory` against a temporary SQLite file.
- Error shape and time rules shared with the UI: [Principles and Patterns](Principles%20and%20Patterns.md).
- Owner: `@web-app`.
