---
id: 5667d7fc
type: Component Design
title: Booking Rules
description: The domain library's entities and the BookingRules checks every new booking must pass, with their order, error codes and messages.
tags: [lld, web-app, domain, booking-rules, validation, overlap, minimum-gap]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:06:00Z }
updated: { by: process:dev-document, at: 2026-11-30T18:49:33Z }
---

# Booking Rules

`BookingRules.Validate` returns every rule a new booking breaks, as a list of
`BookingError(Code, Message)`; an empty list means the booking is valid. The library
`src/RoomBooking.Domain` holds these rules and the entities, and references no other
package or project. Part of the [Web App](00%20Overview.md) container.

## Structure

```mermaid
flowchart LR
    REQ["BookingRequest\nRoomId · Title · Organizer · Start · End"]:::context
    EX["existing bookings\n(any rooms)"]:::context
    V["BookingRules.Validate"]:::required
    TXT["CheckText\ntopic, organizer"]:::required
    TIME["CheckTimes\norder, length, day, hours"]:::required
    CONF["Conflict check\nsame room, earliest by Start"]:::required
    OV["Overlaps\nhalf-open intersection"]:::required
    GAP["WithMinimumGap\nStart − 10 min … End + 10 min,\nclamped to the DateTime range"]:::required
    OUT["IReadOnlyList&lt;BookingError&gt;"]:::context
    SVC["BookingService.CreateAsync\npre-filter"]:::context

    REQ --> V
    EX --> V
    V --> TXT
    V --> TIME
    V -->|"only if CheckTimes found nothing"| CONF
    CONF --> OV
    CONF --> GAP
    SVC -->|"same window"| GAP
    TXT --> OUT
    TIME --> OUT
    CONF --> OUT

    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
```

| Type | Role | Source |
| ---- | ---- | ------ |
| `Booking` | Stored booking: `Id`, `RoomId`, required `Title` and `Organizer`, `Start`, `End`; office-local, half-open `[Start, End)` | [Booking.cs](../../../src/RoomBooking.Domain/Booking.cs) |
| `Room` | Bookable room: `Id`, required `Name`, `Capacity` (seats) | [Room.cs](../../../src/RoomBooking.Domain/Room.cs) |
| `BookingRequest` | Positional record with the data of a new booking before validation | [BookingRequest.cs](../../../src/RoomBooking.Domain/BookingRequest.cs) |
| `BookingErrorCode`, `BookingError` | Eleven codes; the record pairs a code with a message shown to the user as is | [BookingError.cs](../../../src/RoomBooking.Domain/BookingError.cs) |
| `BookingRules` | Static constants and `Validate`, `Overlaps`, `WithMinimumGap` | [BookingRules.cs](../../../src/RoomBooking.Domain/BookingRules.cs) |

## Rules, in evaluation order

| # | Check | Code | Message | Source |
| - | ----- | ---- | ------- | ------ |
| 1 | Topic present (not null or white space) | `TitleRequired` | "A topic is required." | [BookingRules.cs:31-32, 88-94](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 1 | Trimmed topic ≤ 200 characters | `TitleTooLong` | "A topic must be at most 200 characters long." | [BookingRules.cs:31-32, 95-98](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 2 | Organizer present | `OrganizerRequired` | "The organizer's name is required." | [BookingRules.cs:33-34, 88-94](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 2 | Trimmed organizer ≤ 100 characters | `OrganizerTooLong` | "The organizer's name must be at most 100 characters long." | [BookingRules.cs:33-34, 95-98](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 3 | `Start < End`; when broken, no other time check runs | `StartNotBeforeEnd` | "The start time must be before the end time." | [BookingRules.cs:105-110](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 4 | `End - Start ≥ 15 minutes` | `TooShort` | "A booking must last at least 15 minutes." | [BookingRules.cs:112-116](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 5 | Start and end on the same date | `SpansMultipleDays` | "A booking must start and end on the same day." | [BookingRules.cs:118-122](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 6 | Otherwise: start ≥ 09:00 and end ≤ 19:00 | `OutsideWorkingHours` | "Bookings are only allowed during working hours, 09:00–19:00." | [BookingRules.cs:123-127](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 7 | Only when checks 3–6 found nothing: no existing booking of the same room overlaps | `Overlap` | "The room is already booked from HH:mm to HH:mm ("topic")." for the earliest overlapping booking | [BookingRules.cs:39-53](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 8 | Only when check 7 found nothing: no booking of the same room intersects the request widened by the minimum gap (10 minutes) on both sides; exactly 10 minutes apart is allowed | `GapTooShort` | "The room is booked from HH:mm to HH:mm ("topic"); bookings of the same room need at least 10 minutes between them." for the earliest such booking | [BookingRules.cs:54-65](../../../src/RoomBooking.Domain/BookingRules.cs) |

`UnknownRoom` exists in the enum but `BookingRules` never returns it: `BookingService`
adds it ([BookingError.cs:18-19](../../../src/RoomBooking.Domain/BookingError.cs)).
Text checks (1–2) are independent of the rest, so one call can return a text error
together with a time error or a conflict error. Checks 7 and 8 give at most one
conflict error per call.

## Flow

`Validate(request, existingBookings)` runs `CheckText` for topic and organizer, then
`CheckTimes`, then the conflict check
([BookingRules.cs:27-69](../../../src/RoomBooking.Domain/BookingRules.cs)):

```mermaid
flowchart TD
    T{"CheckTimes\nfound an error?"}:::required
    SKIP["No conflict check"]:::context
    SR["Same-room bookings from existingBookings,\nordered by Start"]:::required
    O{"First one that Overlaps\nrequest.Start … request.End?"}:::required
    G{"First one that Overlaps\nWithMinimumGap(request.Start, request.End)?"}:::required
    E1["Overlap error"]:::required
    E2["GapTooShort error"]:::required
    OK["No conflict error"]:::context

    T -->|"yes"| SKIP
    T -->|"no"| SR --> O
    O -->|"found"| E1
    O -->|"none"| G
    G -->|"found"| E2
    G -->|"none"| OK

    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
```

Bookings of other rooms in `existingBookings` are ignored. When bookings sit within the
gap on both sides, the earlier one is reported.

## Contracts

- **Overlap:** `aStart < bEnd && bStart < aEnd`. Back-to-back bookings (one ends at
  11:00, the next starts at 11:00) do not overlap; a new back-to-back booking is
  rejected by check 8 instead
  ([BookingRules.cs:71-76](../../../src/RoomBooking.Domain/BookingRules.cs)).
- **Minimum gap:** `MinimumGap` is 10 minutes
  ([BookingRules.cs:12-13](../../../src/RoomBooking.Domain/BookingRules.cs)).
  `WithMinimumGap(start, end)` returns `[start − 10 min, end + 10 min)`. A booking exactly
  10 minutes away only touches that interval, and touching is not an overlap. The
  helper compares distances to the range bounds and clamps to `DateTime.MinValue` and
  `DateTime.MaxValue`, so it never throws, even for unvalidated input
  ([BookingRules.cs:78-86](../../../src/RoomBooking.Domain/BookingRules.cs)). `Validate`
  and the [Booking Service](Booking%20Service.md) pre-filter both use it, so the two
  cannot drift apart.
- **Caller contract:** `existingBookings` must hold every same-room booking that
  intersects `WithMinimumGap(request.Start, request.End)`. Other bookings (other rooms,
  or farther away than the gap) are ignored, so a caller may pass more
  ([BookingRules.cs:20-25](../../../src/RoomBooking.Domain/BookingRules.cs)).
- **Limits as constants:** `OpeningTime` 09:00, `ClosingTime` 19:00, `MinimumDuration`
  15 minutes, `MinimumGap` 10 minutes, `TitleMaxLength` 200, `OrganizerMaxLength` 100
  ([BookingRules.cs:9-16](../../../src/RoomBooking.Domain/BookingRules.cs)). The EF
  Core column lengths and the form's `maxlength` read the two length constants.
- **No time zone logic:** all values are office-local; nothing is converted
  ([BookingRules.cs:6](../../../src/RoomBooking.Domain/BookingRules.cs)).
- **Culture-independent messages:** times and minute counts inside messages are
  formatted with `CultureInfo.InvariantCulture`
  ([BookingRules.cs:132-133](../../../src/RoomBooking.Domain/BookingRules.cs)).

## Constraints

- Every rule has a case in
  [BookingRulesTests.cs](../../../tests/RoomBooking.Domain.Tests/BookingRulesTests.cs)
  (43 test cases, `dotnet test tests/RoomBooking.Domain.Tests`).
- The rules check new bookings only. Back-to-back bookings stored before the minimum
  gap existed stay as they are.
- The library targets `net10.0` with nullable reference types and has no package or
  project references
  ([RoomBooking.Domain.csproj](../../../src/RoomBooking.Domain/RoomBooking.Domain.csproj)).
- Owner: `@domain-dev`.
