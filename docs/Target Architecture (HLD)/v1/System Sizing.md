---
id: 79bf09c2
type: System Sizing
title: System Sizing — v1
description: Capacity exercise for the small-office workload — bookings, data growth, concurrent circuits, page-load transfer and write serialization against the limits of one Web App process and one SQLite file.
tags: [hld, sizing, capacity, blazor-server, sqlite]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:12:00Z }
updated: { by: process:dev-document, at: 2026-11-30T18:49:33Z }
---

# System Sizing — v1

The rooms, not the software, are the limiting resource. At the confirmed small-office
workload the system uses about 42 % of its rooms' daily capacity (40 of 96 bookings), a
few megabytes of server memory for circuits and a few megabytes of disk per year.

## Workload boundary

One office, one Web App process, one SQLite file on that machine's disk. The browser
holds a Blazor Interactive Server circuit for as long as the schedule page is open; API
clients make plain HTTP requests.

```mermaid
flowchart LR
    U(["≤ 10 people on the\nschedule page at once"]):::context
    W["Web App process\n1 circuit per open page"]:::required
    D[("SQLite file\none writer at a time")]:::required
    U -->|"≤ 40 bookings / day"| W --> D
    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
```

## Inputs

Units are decimal (1 KB = 1,000 B, 1 MB = 1,000,000 B). Microsoft states its
planning baseline as 1.3 GB for 5,000 users, "~273 KB per user"; that figure matches
binary units (1.3 GiB ÷ 5,000 ≈ 273 KiB ≈ 280 KB). This page uses 280 KB.

| Input | Value | Unit | Provenance |
| ----- | ----- | ---- | ---------- |
| Staff | 50 | people | Planning assumption, confirmed by the developer at launch (Q8) |
| Rooms | 4 | rooms | Seed data ([Schema](../../System%20Architecture%20%28LLD%29/Database/Schema.md)) |
| Bookings created | ≤ 40 | bookings/day | Planning assumption, confirmed (Q8) |
| People on the schedule page at once | ≤ 10 | circuits | Planning assumption, confirmed (Q8) |
| Bookable window | 600 | minutes/day (09:00–19:00) | Booking rules |
| Minimum booking | 15 | minutes | Booking rules |
| Minimum gap | 10 | minutes | Booking rules |
| Bookable days | 365 | days/year (weekends allowed) | README at commit `936e9d7` |
| Topic / organizer maximum | 200 / 100 | characters | Booking rules, EF Core model |
| Circuit memory, minimal app | ≈ 250 KB for a minimal app, as Microsoft states it; 280 KB planning baseline | per circuit | Microsoft Learn, [Host and deploy server-side Blazor apps — Scalability](https://learn.microsoft.com/en-us/aspnet/core/blazor/host-and-deploy/server/?view=aspnetcore-10.0#scalability) |
| Disconnected circuit retention | 3 | minutes (default) | Microsoft Learn, [memory management](https://learn.microsoft.com/en-us/aspnet/core/blazor/host-and-deploy/server/memory-management?view=aspnetcore-10.0) |
| Static assets per first page load | 213,381 raw / 58,490 gzip | bytes | Measured at launch: `blazor.web.js` 10.0.12, `app.css`, scoped CSS bundle, `ReconnectModal.razor.js` |

## Demand and limits

| Dimension | Calculation | Result | Limit / headroom |
| --------- | ----------- | ------ | ---------------- |
| Room capacity | Per room, n bookings need n × 15 min + (n − 1) × 10 min ≤ 600 min, so n = ⌊(600 + 10) ÷ (15 + 10)⌋ = 24; × 4 rooms | 96 bookings/day maximum | 40 ÷ 96 ≈ 42 % used. Applies to new bookings; a day holding back-to-back bookings stored before the minimum-gap rule can hold up to 160 (4 × 600 ÷ 15) |
| Data growth (upper bound) | 40 bookings/day × 365 days/year | 14,600 rows/year | — |
| Row size (estimate, ASCII text at maximum length) | table record: 300 B text + 2 × 19 B times + ≈ 15 B ids, record header and cell overhead; index entry `(RoomId, Start)`: 19 B start + ≈ 15 B ids and overhead | ≈ 390 B/booking | Excludes page free space; non-ASCII topics can triple the text part |
| Disk per year | 14,600 rows × 390 B | ≈ 5.7 MB/year | Not a constraint for a local file |
| Circuit memory | 10 circuits × 280 KB + up to 10 disconnected circuits × 280 KB | ≈ 2.8 MB, ≈ 5.6 MB worst case | Microsoft names memory as likely the first resource a single server exhausts. No host is defined for v1; compare 5.6 MB with its memory once one is chosen |
| First-load transfer | 10 people × 58,490 B gzip | ≈ 0.6 MB per wave of first visits | Assets use fingerprinted URLs (`@Assets[...]`), so repeat visits can be served from the browser cache |
| Write burst | 10 people submit at the same moment | 10 create transactions, run one at a time under SQLite's write lock | Correctness checked: 10 parallel creates for one slot give one 201 and nine 409 ([Booking Service](../../System%20Architecture%20%28LLD%29/Web%20App/Booking%20Service.md)) |

## Sensitivity

- **All 50 staff open the page at once:** 50 × 280 KB ≈ 14 MB of circuit memory,
  five times the planned figure.
- **Bookings per day:** the rules cap four rooms at 96 new bookings a day; each added room
  raises that cap by 24 and the yearly upper bound proportionally.
- **Circuit size:** the 280 KB figure is Microsoft's general planning baseline (its minimal-app figure is ≈ 250 KB). This
  app's circuit also holds the shown day's rooms and bookings (at most 96 booking rows,
  up to 160 on a day with back-to-back bookings stored before the minimum-gap rule), so
  its real size is unmeasured.

## Next capacity validation

Measure the Web App process's memory and the create response time with 10 open schedule
pages and a burst of 10 simultaneous creates. No load test or memory measurement has
been run; the figures above are estimates, not test results.
