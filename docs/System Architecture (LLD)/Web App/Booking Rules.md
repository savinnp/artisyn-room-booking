---
id: 5667d7fc
type: Component Design
title: Booking Rules
description: The domain library's entities and the BookingRules checks every new booking must pass, with their order, error codes and messages.
tags: [lld, web-app, domain, booking-rules, validation, overlap]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:06:00Z }
updated: { by: artisyn-harness/4.2, at: 2026-11-28T17:47:52Z }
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
    V["BookingRules.Validate"]:::required
    TXT["CheckText\ntopic, organizer"]:::required
    TIME["CheckTimes\norder, length, day, hours"]:::required
    OV["Overlaps\nhalf-open intersection"]:::required
    OUT["IReadOnlyList&lt;BookingError&gt;"]:::context
    EX["existing bookings\n(any rooms)"]:::context

    REQ --> V
    EX --> V
    V --> TXT
    V --> TIME
    V -->|"only if CheckTimes found nothing"| OV
    TXT --> OUT
    TIME --> OUT
    OV --> OUT

    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
```

| Type | Role | Source |
| ---- | ---- | ------ |
| `Booking` | Stored booking: `Id`, `RoomId`, required `Title` and `Organizer`, `Start`, `End`; office-local, half-open `[Start, End)` | [Booking.cs](../../../src/RoomBooking.Domain/Booking.cs) |
| `Room` | Bookable room: `Id`, required `Name`, `Capacity` (seats) | [Room.cs](../../../src/RoomBooking.Domain/Room.cs) |
| `BookingRequest` | Positional record with the data of a new booking before validation | [BookingRequest.cs](../../../src/RoomBooking.Domain/BookingRequest.cs) |
| `BookingErrorCode`, `BookingError` | Ten codes; the record pairs a code with a message shown to the user as is | [BookingError.cs](../../../src/RoomBooking.Domain/BookingError.cs) |
| `BookingRules` | Static constants and `Validate`, `Overlaps` | [BookingRules.cs](../../../src/RoomBooking.Domain/BookingRules.cs) |

## Rules, in evaluation order

| # | Check | Code | Message | Source |
| - | ----- | ---- | ------- | ------ |
| 1 | Topic present (not null or white space) | `TitleRequired` | "A topic is required." | [BookingRules.cs:26-27, 59-65](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 1 | Trimmed topic ≤ 200 characters | `TitleTooLong` | "A topic must be at most 200 characters long." | [BookingRules.cs:66-69](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 2 | Organizer present | `OrganizerRequired` | "The organizer's name is required." | [BookingRules.cs:28-29](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 2 | Trimmed organizer ≤ 100 characters | `OrganizerTooLong` | "The organizer's name must be at most 100 characters long." | [BookingRules.cs:28-29, 66-69](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 3 | `Start < End`; when broken, no other time check runs | `StartNotBeforeEnd` | "The start time must be before the end time." | [BookingRules.cs:76-81](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 4 | `End - Start ≥ 15 minutes` | `TooShort` | "A booking must last at least 15 minutes." | [BookingRules.cs:83-87](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 5 | Start and end on the same date | `SpansMultipleDays` | "A booking must start and end on the same day." | [BookingRules.cs:89-93](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 6 | Otherwise: start ≥ 09:00 and end ≤ 19:00 | `OutsideWorkingHours` | "Bookings are only allowed during working hours, 09:00–19:00." | [BookingRules.cs:94-98](../../../src/RoomBooking.Domain/BookingRules.cs) |
| 7 | Only when checks 3–6 found nothing: no existing booking of the same room overlaps | `Overlap` | "The room is already booked from HH:mm to HH:mm ("topic")." for the earliest conflicting booking | [BookingRules.cs:35-47](../../../src/RoomBooking.Domain/BookingRules.cs) |

`UnknownRoom` exists in the enum but `BookingRules` never returns it: `BookingService`
adds it ([BookingError.cs:15-16](../../../src/RoomBooking.Domain/BookingError.cs)).
Text checks (1–2) and time checks (3–6) are independent, so one call can return a
text error and a time error together.

## Flow

`Validate(request, existingBookings)` runs `CheckText` for topic and organizer, then
`CheckTimes`. When `CheckTimes` returns no error, it filters `existingBookings` to the
request's room, keeps those where `Overlaps(request.Start, request.End, b.Start, b.End)`
holds, and reports the one with the earliest `Start`
([BookingRules.cs:22-50](../../../src/RoomBooking.Domain/BookingRules.cs)). Bookings of
other rooms in `existingBookings` are ignored.

## Contracts

- **Overlap:** `aStart < bEnd && bStart < aEnd`. Back-to-back bookings (one ends at
  11:00, the next starts at 11:00) do not overlap
  ([BookingRules.cs:52-57](../../../src/RoomBooking.Domain/BookingRules.cs)).
- **Limits as constants:** `OpeningTime` 09:00, `ClosingTime` 19:00, `MinimumDuration`
  15 minutes, `TitleMaxLength` 200, `OrganizerMaxLength` 100
  ([BookingRules.cs:9-14](../../../src/RoomBooking.Domain/BookingRules.cs)). The EF
  Core column lengths and the form's `maxlength` read the two length constants.
- **No time zone logic:** all values are office-local; nothing is converted
  ([BookingRules.cs:6](../../../src/RoomBooking.Domain/BookingRules.cs)).
- **Culture-independent messages:** times inside messages are formatted with
  `CultureInfo.InvariantCulture` ([BookingRules.cs:103-104](../../../src/RoomBooking.Domain/BookingRules.cs)).

## Constraints

- Every rule has a case in
  [BookingRulesTests.cs](../../../tests/RoomBooking.Domain.Tests/BookingRulesTests.cs)
  (27 test cases, `dotnet test tests/RoomBooking.Domain.Tests`).
- The library targets `net10.0` with nullable reference types and has no package or
  project references
  ([RoomBooking.Domain.csproj](../../../src/RoomBooking.Domain/RoomBooking.Domain.csproj)).
- Owner: `@domain-dev`.
