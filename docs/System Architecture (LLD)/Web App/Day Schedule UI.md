---
id: 5ca7e158
type: Component Design
title: Day Schedule UI
description: The Blazor Interactive Server UI — the one-day schedule page, its layout, day navigation, booking form, delete action and page shell.
tags: [lld, web-app, blazor, ui, schedule-page, accessibility]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:06:00Z }
updated: { by: artisyn-harness/4.2, at: 2026-11-28T17:54:56Z }
---

# Day Schedule UI

The UI is one interactive page, the schedule page (`Home.razor` at `/`): it shows one
day's bookings as a grid of rooms × working hours. It books and deletes through
`BookingService` over the Blazor Interactive Server circuit and never calls the HTTP
API. Part of the [Web App](00%20Overview.md) container.

## Layout

```mermaid
flowchart TB
    subgraph PAGE ["MainLayout: header 'Room booking' · main"]
        direction LR
        subgraph DAY ["section.day — 'Bookings for the day'"]
            direction TB
            BAR["h1 'Tuesday, 15 January 2030'\n‹ · Today · › · date picker"]:::required
            GRID["schedule grid\ncorner | Oak | Maple | Pine | Cedar\n09:00 … 18:30 labels | booking blocks with ✕"]:::required
            BAR --> GRID
        end
        subgraph ASIDE ["aside.new-booking — 'New booking'"]
            direction TB
            FORM["for Tue, 15 Jan 2030\nRoom · Topic · Organizer · Start · End\n[Book]"]:::required
            MSG["error list (role=alert)\nor success line (role=status)"]:::context
            FORM --> MSG
        end
        DAY ~~~ ASIDE
    end
    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
```

- The grid has a 4rem time column plus one `minmax(9rem, 1fr)` column per room, from the
  `--room-count` CSS variable; it scrolls sideways when the rooms do not fit
  ([app.css:118-129](../../../src/RoomBooking.Web/wwwroot/app.css)).
- Time labels repeat every 30 minutes from 09:00. A booking block is absolutely
  positioned: `top` and `height` are its offset and length as a percentage of the
  600 working minutes ([Home.razor:31-36, 201-211](../../../src/RoomBooking.Web/Components/Pages/Home.razor)).
- Below 900px wide the form moves above the schedule (`column-reverse`)
  ([app.css:62-67](../../../src/RoomBooking.Web/wwwroot/app.css)).

## Structure

| Piece | Role | Source |
| ----- | ---- | ------ |
| `App.razor` | HTML shell: `app.css`, scoped styles, `blazor.web.js`, `Routes`, `ReconnectModal` | [App.razor](../../../src/RoomBooking.Web/Components/App.razor) |
| `Routes.razor` | Router with `MainLayout` as default layout, `NotFound` page, focus on `h1` after navigation | [Routes.razor](../../../src/RoomBooking.Web/Components/Routes.razor) |
| `MainLayout.razor` | Header link, `main`, the "unhandled error" bar | [MainLayout.razor](../../../src/RoomBooking.Web/Components/Layout/MainLayout.razor) |
| `Pages/Home.razor` | The schedule page: `@rendermode InteractiveServer`, injects `BookingService` and `NavigationManager` | [Home.razor:1-4](../../../src/RoomBooking.Web/Components/Pages/Home.razor) |
| `Pages/NotFound.razor`, `Pages/Error.razor` | `/not-found` for unknown UI paths; `/Error` for the exception handler outside Development | [NotFound.razor](../../../src/RoomBooking.Web/Components/Pages/NotFound.razor), [Error.razor](../../../src/RoomBooking.Web/Components/Pages/Error.razor) |
| `Layout/ReconnectModal.*` | Dialog shown while the circuit reconnects; retry, resume, reload when rejected | [ReconnectModal.razor.js](../../../src/RoomBooking.Web/Components/Layout/ReconnectModal.razor.js) |

## Flows

```mermaid
sequenceDiagram
    actor U as Person
    participant P as Home.razor
    participant N as NavigationManager
    participant S as BookingService
    U->>P: open / or /?date=2030-01-15
    P->>P: parse date (invalid or missing → server's today)
    P->>S: GetRoomsAsync (first load only), GetBookingsAsync(day)
    U->>N: ‹ / Today / › / date picker
    N->>P: same page, new ?date= → reload bookings, clear messages
    U->>P: Book
    P->>S: CreateAsync(day + Start, day + End)
    alt created
        P->>P: success line, clear topic, reload bookings
    else errors
        P->>P: list every message
    end
    U->>P: ✕ on a booking
    P->>S: DeleteAsync(id)
    P->>P: "Deleted …" or "… had already been deleted.", reload
```

- **Day from the URL.** `?date=yyyy-MM-dd` is bound with `[SupplyParameterFromQuery]`;
  navigation rewrites only that query parameter, so the day survives a reload
  ([Home.razor:118-156](../../../src/RoomBooking.Web/Components/Pages/Home.razor)).
- **Today** is `DateTime.Now` on the server: the server clock is the office clock
  ([Home.razor:128-129](../../../src/RoomBooking.Web/Components/Pages/Home.razor)).
- **Create.** The form defaults to the first room and 09:00–10:00. Empty time inputs
  give "Start and end times are required." without calling the service; otherwise all
  rule messages come from `BookingService` and show as a list. After a success the
  topic is cleared and the organizer kept
  ([Home.razor:166-191, 219-226](../../../src/RoomBooking.Web/Components/Pages/Home.razor)).
- **Delete** has no confirmation step ([Home.razor:193-199](../../../src/RoomBooking.Web/Components/Pages/Home.razor)).

## Contracts and constraints

- Reads and writes only through `BookingService`; no `RoomBookingDbContext` in
  `Components/` (checked by `@architect`'s integrity grep).
- Topic and organizer inputs carry `maxlength` from `BookingRules`; the rules still
  validate on the server ([Home.razor:74-81](../../../src/RoomBooking.Web/Components/Pages/Home.razor)).
- Dates, times and CSS percentages are formatted with the invariant culture, so a
  server culture with a decimal comma cannot break the inline styles
  ([Home.razor:209-217](../../../src/RoomBooking.Web/Components/Pages/Home.razor)).
- Accessibility hooks: labelled day navigation and delete buttons, `aria-label` on the
  schedule section, `aria-labelledby` on the new-booking `aside`, `role="alert"`/`role="status"` on
  messages, focus moved to `h1` after navigation.
- No automated UI tests exist; the API tests cover the shared service behavior.
- Shared conventions: [Principles and Patterns](Principles%20and%20Patterns.md). Owner: `@web-app`.
