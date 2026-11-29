---
id: 21927675
type: Component Registry
title: System Architecture (LLD) Registry
description: One row per LLD document — its container, the component it covers and the code it was written from.
tags: [lld, registry, components, web-app, database]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:06:00Z }
updated: { by: artisyn-harness/4.2, at: 2026-11-28T17:06:00Z }
---

# System Architecture (LLD)

What is built today, container by container. Folder names match the HLD containers in
`../Target Architecture (HLD)/`; each container starts with `00 Overview.md`.

| Container | Document | Covers | Code |
| --------- | -------- | ------ | ---- |
| Web App | [00 Overview](Web%20App/00%20Overview.md) | Component view, key decisions, request path | `src/RoomBooking.Web`, `src/RoomBooking.Domain` |
| Web App | [Booking Rules](Web%20App/Booking%20Rules.md) | Entities and every rule a new booking must pass | `src/RoomBooking.Domain` |
| Web App | [Booking Service](Web%20App/Booking%20Service.md) | Shared operations and the create transaction | `src/RoomBooking.Web/Bookings` |
| Web App | [HTTP API](Web%20App/HTTP%20API.md) | `/api` endpoints, DTOs, ProblemDetails errors | `src/RoomBooking.Web/Api` |
| Web App | [Day Schedule UI](Web%20App/Day%20Schedule%20UI.md) | Schedule page layout, navigation, form, page shell | `src/RoomBooking.Web/Components`, `wwwroot/app.css` |
| Web App | [Hosting and Configuration](Web%20App/Hosting%20and%20Configuration.md) | Startup, pipeline, configuration keys, local run | `src/RoomBooking.Web/Program.cs`, `appsettings*.json` |
| Web App | [Principles and Patterns](Web%20App/Principles%20and%20Patterns.md) | Time, culture, errors, contexts, validation, limits | across `src/` |
| Database | [00 Overview](Database/00%20Overview.md) | Tables, file location, lifecycle | `src/RoomBooking.Web/Data`, `Program.cs` |
| Database | [Schema](Database/Schema.md) | Columns, key, index, seed data, queries | `src/RoomBooking.Web/Data/RoomBookingDbContext.cs` |
