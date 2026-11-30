---
id: 7914ab7f
type: Guide
title: Terminology
description: The approved term for each Room Booking concept that has more than one plausible name, with the synonyms docs must not use.
tags: [terminology, glossary, documentation, booking, docs-writer]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:05:00Z }
updated: { by: process:dev-document, at: 2026-11-30T18:49:33Z }
---

# Terminology

_The approved term for each project concept that has more than one plausible name._

---

## Why

A concept named three different ways across three documents reads as three concepts until a reader checks. This registry fixes one approved term per concept so `docs-writer` and every story artifact use the same word every time.

See `01 Principles.md`'s "One term per concept" rule in Manner — this file is that rule's data.

---

## How this fills up

- **At launch**, if this file has no rows yet, the orchestrator scans existing code identifiers, README/doc nouns, and confirmed Q&A domain language for recurring project-specific terms and seeds an initial set. Skipped if rows already exist — launch never overwrites an established registry.
- **During `/dev document`**, `docs-writer` appends a row for any project term a story coins that isn't here yet.
- **Anywhere else**, add a row by hand the moment two documents start using different words for the same thing.

A term stays out of this table if it's standard English, a well-known industry term (HTTP, Blazor, EF Core, SQLite), or used exactly once — the registry is for project-specific concepts at risk of drifting, not a full glossary.

---

## Registry

| Term | Approved form | Forbidden synonyms | Definition | Introduced in |
| ---- | ------------- | ------------------ | ---------- | ------------- |
| Booking | booking | reservation, event, appointment | One room reserved for one half-open time interval `[Start, End)` on one day; the `Booking` entity | launch |
| Room | room | meeting room (in prose after first use), space, resource | A bookable meeting room with a name and a seat count; the `Room` entity, four seeded on first start | launch |
| Topic | topic | subject, meeting name | What a booking is about. Shown as "Topic" in the UI and README; stored in the `Title` property and the API's `title` field | launch |
| Organizer | organizer | owner, booker, host, user | The person who made the booking, entered as plain text; there is no sign-in | launch |
| Booking rules | booking rules | validation rules, constraints, business rules | The checks in `BookingRules` that every new booking must pass | launch |
| Working hours | working hours | opening hours, office hours, business hours | 09:00–19:00, the only time a booking may occupy; ending exactly at 19:00 is allowed | launch |
| Office-local time | office-local time | server time, UTC, local time (unqualified) | Wall-clock time in the office's time zone, stored and exchanged without a UTC offset | launch |
| Overlap | overlap | clash, collision, double booking | Two bookings of the same room whose intervals intersect. The API answers it with 409 and the title "Booking conflict"; the same 409 also answers a gap shorter than the minimum gap, which is not an overlap | launch |
| Back-to-back bookings | back-to-back bookings | adjacent bookings, consecutive bookings | One booking ends exactly when the next starts in the same room. Not an overlap, but a new one is rejected because it breaks the minimum gap; back-to-back bookings stored before that rule stay | launch |
| Minimum gap | minimum gap | buffer, break, padding, spacing, cooldown | The at least 10 minutes that must stay free between two bookings of the same room (`BookingRules.MinimumGap`); exactly 10 minutes is allowed. A shorter gap is rejected with `GapTooShort` and, in the API, 409 "Booking conflict". Applies to new bookings only | DEV-20261129-R7KD |
| Schedule page | schedule page | calendar, timetable, day grid | The one-day page (`Home.razor`): rooms as columns, working hours as rows, plus the new-booking form | launch |
| Story | story | ticket, issue, task | One unit of `/dev` work with a local ID `DEV-YYYYMMDD-XXXX` and a folder under `docs/Stories/`; there is no issue tracker | launch |
