---
id: bef8a43a
type: Component Design
title: Web App Principles and Patterns
description: The implemented patterns shared by the Web App's components — office-local time, invariant culture, error shape, one context per operation, layered validation and a single source for limits.
tags: [lld, web-app, patterns, time, culture, problem-details, ef-core]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:06:00Z }
updated: { by: process:dev-document, at: 2026-11-30T18:49:33Z }
---

# Web App Principles and Patterns

Six patterns recur across the [Web App](00%20Overview.md) components: office-local
time, invariant culture, errors as messages then ProblemDetails, one context per
operation, layered validation and limits in one place. Component docs link here
instead of repeating them.

## How a new booking is validated

Validation is layered: the edge checks shape, `BookingService` reads the data inside
the write transaction, `BookingRules` checks the request, and `BookingService` combines
the rule errors with an unknown-room error before it decides. Every error ends up as a
message.

```mermaid
flowchart LR
    IN(["New booking\nform submit or POST"]):::context
    EDGE["Edge checks\nAPI: required fields, no UTC offset\nUI: both times present"]:::required
    SVC["Booking Service\nwrite transaction:\nroom exists?, same-room bookings that\noverlap or fall within the minimum gap"]:::required
    RULES["Booking rules\ntext, times, working hours,\noverlap, minimum gap"]:::required
    OUT["Messages\nUI list, or ProblemDetails 400 / 409"]:::context
    OK["Insert and commit"]:::context

    IN --> EDGE
    EDGE -->|"incomplete"| OUT
    EDGE -->|"complete"| SVC
    SVC -->|"request + nearby bookings"| RULES
    RULES -->|"rule errors"| SVC
    SVC -->|"any error (rules or unknown room)"| OUT
    SVC -->|"none"| OK

    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
```

## Where each pattern applies

| Pattern | Day Schedule UI | HTTP API | Booking Service | Booking Rules | Data access |
| ------- | --------------- | -------- | --------------- | ------------- | ----------- |
| Office-local time | ✓ | ✓ | — | ✓ | — |
| Invariant culture | ✓ | — | — | ✓ | — |
| Errors as messages, then ProblemDetails | ✓ | ✓ | ✓ | ✓ | — |
| One context per operation | — | — | ✓ | — | — |
| Layered validation | ✓ | ✓ | ✓ | ✓ | — |
| Limits in one place | ✓ | — | ✓ | ✓ | ✓ |

## Patterns

| Pattern | Rule as implemented | Evidence | Exceptions |
| ------- | ------------------- | -------- | ---------- |
| Office-local time | Booking times are `DateTime` values with `Kind` `Unspecified` meaning office wall-clock time. Nothing converts them. The API rejects a value with a UTC offset; the UI builds times from the shown day and a `TimeOnly` | [Booking.cs:4-7](../../../src/RoomBooking.Domain/Booking.cs), [BookingEndpoints.cs:79-90](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs), [Home.razor:177-178](../../../src/RoomBooking.Web/Components/Pages/Home.razor) | "Today" is the server's `DateTime.Now`; the server must run in the office time zone ([Home.razor:128-129](../../../src/RoomBooking.Web/Components/Pages/Home.razor)) |
| Invariant culture | Dates, times, rule messages and inline CSS percentages are formatted with `CultureInfo.InvariantCulture`, so output never depends on the server culture | [BookingRules.cs:132-133](../../../src/RoomBooking.Domain/BookingRules.cs), [Home.razor:209-217](../../../src/RoomBooking.Web/Components/Pages/Home.razor) | Integers are interpolated directly (length limits and ids in messages, `--room-count`, seat counts). Non-negative integers print the same in every culture; the 404 and unknown-room messages echo the requested id, which can be negative |
| Errors as messages, then ProblemDetails | Rules return `BookingError(Code, Message)` lists; the UI shows the messages as a list, the API wraps them in ProblemDetails (`detail` joined, `errors` listed) with 400, 404 or 409 | [BookingRules.cs:27-69](../../../src/RoomBooking.Domain/BookingRules.cs), [Home.razor:95-105](../../../src/RoomBooking.Web/Components/Pages/Home.razor), [BookingEndpoints.cs:94-100](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs) | Framework errors (malformed JSON, unknown `/api` route) are ProblemDetails without an `errors` list; outside Development the `/api` status-code pages give them that body ([Program.cs:36-38](../../../src/RoomBooking.Web/Program.cs)) |
| One context per operation | Every `BookingService` method creates a `RoomBookingDbContext` from `IDbContextFactory` and disposes it before returning; reads use `AsNoTracking()` | [BookingService.cs:16-83](../../../src/RoomBooking.Web/Bookings/BookingService.cs) | Startup schema creation uses its own short-lived context ([Program.cs:26-29](../../../src/RoomBooking.Web/Program.cs)) |
| Layered validation | Input shape at the edge (API: required fields, no offset; UI: both times present), booking rules in `BookingRules`, room existence and the same-room bookings that overlap or fall within the minimum gap in `BookingService` inside the create transaction | [BookingEndpoints.cs:44-56](../../../src/RoomBooking.Web/Api/BookingEndpoints.cs), [Home.razor:171-175](../../../src/RoomBooking.Web/Components/Pages/Home.razor), [BookingService.cs:42-57](../../../src/RoomBooking.Web/Bookings/BookingService.cs) | — |
| Limits in one place | `BookingRules.TitleMaxLength` (200) and `OrganizerMaxLength` (100) feed the rules, the EF Core column lengths and the form `maxlength`; opening and closing time feed the rules and the grid; `MinimumGap` (10 minutes) feeds the gap rule and, through `WithMinimumGap`, the `BookingService` pre-filter | [RoomBookingDbContext.cs:28-29](../../../src/RoomBooking.Web/Data/RoomBookingDbContext.cs), [Home.razor:76-80, 115-116](../../../src/RoomBooking.Web/Components/Pages/Home.razor), [BookingRules.cs:78-86](../../../src/RoomBooking.Domain/BookingRules.cs), [BookingService.cs:52](../../../src/RoomBooking.Web/Bookings/BookingService.cs) | `Room.Name` length 100 is a literal in the model ([RoomBookingDbContext.cs:16](../../../src/RoomBooking.Web/Data/RoomBookingDbContext.cs)) |

## Applying them to a change

- A new booking field: add it to `Booking`/`BookingRequest`, add its rule and message in
  `BookingRules`, map it in `RoomBookingDbContext`, expose it in the API DTOs and the
  form. The local database file must then be recreated (guarded step).
- A new endpoint: put the logic in `BookingService`, keep the endpoint to input checks
  and mapping, and return errors through `Problem(...)`.
- A new view of the schedule: load through `BookingService` and format with the
  invariant culture.

Owner: `@web-app` (Web) with `@domain-dev` for the rules.
