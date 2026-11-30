---
type: Dev Intent
title: DEV-20261129-R7KD 10-minute gap between bookings - Intent
description: What the story means - a new booking must leave at least 10 minutes before and after any other booking of the same room.
tags: [story, intent, booking-rules, gap]
generated: { by: process:dev-context, at: 2026-11-29T21:08:00Z }
updated: { by: process:dev-context, at: 2026-11-29T21:08:00Z }
---

# DEV-20261129-R7KD: 10-minute gap between bookings — Intent

**Story:** DEV-20261129-R7KD · **Date:** 2026-11-29 · **Sources:** the developer's `/dev` message
of 2026-11-29 (decisions and must-holds quoted below), the code at commit `1b507ca`, the
docs listed under "Who and what is affected". No approved design exists for this story.

## Problem

Today a room can be booked back to back: one meeting ends at 11:00 and the next starts at
11:00 in the same room ([BookingRules.cs:52-57](../../../../../src/RoomBooking.Domain/BookingRules.cs),
test `Back_to_back_bookings_are_allowed` in
[BookingRulesTests.cs:111-117](../../../../../tests/RoomBooking.Domain.Tests/BookingRulesTests.cs)).
The developer wants a 10-minute gap between bookings of the same room.

## What better looks like

A new booking is rejected when it starts less than 10 minutes after, or ends less than 10
minutes before, another booking of the same room. In the developer's words:

- "A gap of exactly 10 minutes is allowed; less is rejected. It applies both before and after
  an existing booking in the same room. Other rooms are not affected. Opening (09:00) and
  closing (19:00) times are not affected."
- "Example with an existing 10:00-11:00 booking: 11:00-12:00, 11:05-12:00 and 09:00-09:55 are
  rejected; 11:10-12:00 and 09:00-09:50 are allowed; 11:00-12:00 in another room is allowed."
- "The API keeps 409 Conflict for this case. The message names the conflicting booking and
  explains the 10-minute gap."
- "UI: no visual change to the schedule; the user sees the new error message."

## Who and what is affected

- **People:** anyone booking a room, on the schedule page or through the HTTP API.
- **HLD container:** Web App only ([Web App](../../../../Target%20Architecture%20%28HLD%29/v1/Containers/Web%20App.md)),
  which holds both the booking rules (`src/RoomBooking.Domain`) and `BookingService`
  (`src/RoomBooking.Web`). The Database container keeps its schema; only the query the Web App
  sends changes. The scope maps cleanly to one container.
- **Code owners:** `@domain-dev` (booking rules and their tests), `@web-app` (`BookingService`,
  API tests).
- **Docs that say back-to-back bookings are allowed** (named by the developer, confirmed by the
  docs graph search for "back-to-back"):
  [Terminology](../../../../Engineering%20Guide/Documentation/07%20Terminology.md),
  [LLD Booking Rules](../../../../System%20Architecture%20%28LLD%29/Web%20App/Booking%20Rules.md),
  [HLD v1 System Overview](../../../../Target%20Architecture%20%28HLD%29/v1/System%20Overview.md),
  [HLD v1 Web App container](../../../../Target%20Architecture%20%28HLD%29/v1/Containers/Web%20App.md).

## Out of scope

- A configuration setting or a per-room gap: "The gap is a constant in BookingRules, next to
  MinimumDuration: 10 minutes. No configuration setting, no per-room value, no schema change."
- Existing data: "Existing back-to-back bookings stay as they are; the rule applies to new
  bookings only."
- Any visual change to the schedule page.

## Constraints

- "Both overlap spots change together: the rule in BookingRules and the database pre-filter in
  BookingService.CreateAsync, which must also fetch bookings that are within the gap. The check
  and the insert stay in the same transaction." Today the pre-filter
  ([BookingService.cs:49-51](../../../../../src/RoomBooking.Web/Bookings/BookingService.cs)) does
  not fetch a 10:00-11:00 booking for a new 11:05-12:00 request at all.
- "A service or API test fails if only the rule changes (existing 10:00-11:00, new 11:05-12:00
  in the same room returns 409)."
- No schema change, so the developer does not need to delete `roombooking.db`.
- Project conventions hold: office-local times without offsets, invariant-culture formatting of
  times in messages ([CLAUDE.md](../../../../../CLAUDE.md)).

## Open questions

1. **Capacity figures.** [System Sizing](../../../../Target%20Architecture%20%28HLD%29/v1/System%20Sizing.md)
   says four rooms allow at most 160 bookings a day (600 min ÷ 15 min per room), and
   [System Overview](../../../../Target%20Architecture%20%28HLD%29/v1/System%20Overview.md) repeats
   160. With a 10-minute gap one room fits 24 bookings a day (15 + 10 + 15 + … ≤ 600 min), so
   four rooms fit 96, and the planned 40 a day uses about 42 % instead of 25 %. Update these
   figures in this story?
2. **Pre-filter descriptions.** [LLD Schema](../../../../System%20Architecture%20%28LLD%29/Database/Schema.md)
   (query table, "Possible overlaps") and [LLD Booking Service](../../../../System%20Architecture%20%28LLD%29/Web%20App/Booking%20Service.md)
   describe the pre-filter query that this story changes. Update them in this story too?
3. **Message for a real overlap.** When the new booking actually intersects an existing one
   (10:30-11:30 against 10:00-11:00), keep today's message "The room is already booked from
   10:00 to 11:00 ("…")."? The new message about the 10-minute gap would then appear only when
   the bookings do not intersect but are less than 10 minutes apart.

### Answers (developer, 2026-11-29, at the Context sign-off: "Да на все три")

1. Yes: update the capacity figures (160 → 96 bookings a day for four rooms) in System Sizing
   and System Overview in this story.
2. Yes: update the pre-filter descriptions in LLD Schema and LLD Booking Service in this story.
3. Yes: a real overlap keeps today's message; the new 10-minute gap message appears only when the
   bookings do not intersect but are less than 10 minutes apart.
