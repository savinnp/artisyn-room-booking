---
id: 9ea728ca
type: Component Design
title: Hosting and Configuration
description: How Program.cs composes the Web App — service registration, schema creation at startup, the request pipeline, configuration keys and local run settings.
tags: [lld, web-app, hosting, configuration, startup, aspnet-core]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:06:00Z }
updated: { by: artisyn-harness/4.2, at: 2026-11-28T17:40:00Z }
---

# Hosting and Configuration

`Program.cs` is the composition root: it registers the UI, ProblemDetails, the
context factory and `BookingService`, creates the SQLite schema before serving, and
splits error handling between `/api` paths and UI paths. Part of the
[Web App](00%20Overview.md) container.

## Startup sequence

```mermaid
sequenceDiagram
    participant H as Host (dotnet run)
    participant P as Program.cs
    participant C as Configuration
    participant DB as SQLite file
    H->>P: WebApplication.CreateBuilder(args)
    P->>P: AddRazorComponents + InteractiveServer, AddProblemDetails
    P->>P: AddDbContextFactory (connection string resolved lazily), AddScoped BookingService
    P->>P: Build()
    P->>C: ConnectionStrings:RoomBooking (default Data Source=roombooking.db)
    P->>DB: EnsureCreatedAsync — create file, schema, seed rooms if missing
    P->>P: pipeline: exception handler (non-Development), status code pages, antiforgery
    P->>P: MapStaticAssets, MapBookingApi, MapRazorComponents for App
    P->>H: Run()
```

| Step | Behavior | Source |
| ---- | -------- | ------ |
| UI services | Razor components with interactive server render mode | [Program.cs:10-11](../../../src/RoomBooking.Web/Program.cs) |
| Errors | `AddProblemDetails` registers the ProblemDetails service that status-code pages and the exception handler use for error bodies | [Program.cs:12](../../../src/RoomBooking.Web/Program.cs) |
| Data | `AddDbContextFactory<RoomBookingDbContext>`; the options lambda reads the connection string when the first context is created, which lets tests override it | [Program.cs:14-20](../../../src/RoomBooking.Web/Program.cs) |
| Service | `BookingService` scoped | [Program.cs:21](../../../src/RoomBooking.Web/Program.cs) |
| Schema | One context from the factory runs `EnsureCreatedAsync` before the pipeline starts | [Program.cs:25-29](../../../src/RoomBooking.Web/Program.cs) |
| Exceptions | Outside Development, `UseExceptionHandler("/Error")` | [Program.cs:31-34](../../../src/RoomBooking.Web/Program.cs) |
| Status codes | `/api` paths: `UseStatusCodePages` (ProblemDetails body for bodiless errors). Other paths: re-execute `/not-found` | [Program.cs:36-39, 50](../../../src/RoomBooking.Web/Program.cs) |
| Endpoints | Antiforgery, static assets, `/api` group, Razor components | [Program.cs:41-46](../../../src/RoomBooking.Web/Program.cs) |

## Configuration

| Key | Purpose | Default and source | Consumer |
| --- | ------- | ------------------ | -------- |
| `ConnectionStrings:RoomBooking` | SQLite connection string | `Data Source=roombooking.db` in [appsettings.json:2-4](../../../src/RoomBooking.Web/appsettings.json); same value hardcoded as fallback in [Program.cs:56](../../../src/RoomBooking.Web/Program.cs) | `ResolveConnectionString` |
| `Logging:LogLevel` | Log levels | `Information`; `Microsoft.AspNetCore` and EF Core commands at `Warning` ([appsettings.json:5-11](../../../src/RoomBooking.Web/appsettings.json)) | ASP.NET Core logging |
| `AllowedHosts` | Host filtering | `*` ([appsettings.json:12](../../../src/RoomBooking.Web/appsettings.json)) | Host filtering middleware |
| `ASPNETCORE_ENVIRONMENT` | Environment name | `Development` in the `http` launch profile ([launchSettings.json:10](../../../src/RoomBooking.Web/Properties/launchSettings.json)) | Exception handler switch, `appsettings.Development.json` |

`ResolveConnectionString` parses the value with `SqliteConnectionStringBuilder`. A
relative `Data Source` (not `:memory:`) is resolved against the content root, so the
file is `src/RoomBooking.Web/roombooking.db` when started with
`dotnet run --project src/RoomBooking.Web`
([Program.cs:52-64](../../../src/RoomBooking.Web/Program.cs)). No secrets are configured.

## Local run and tests

- The `http` profile listens on `http://localhost:5080` and opens a browser
  ([launchSettings.json:4-12](../../../src/RoomBooking.Web/Properties/launchSettings.json)).
  `dotnet run` is a guarded command: the developer starts the app.
- `RoomBookingAppFactory` sets `ConnectionStrings:RoomBooking` to a temporary file per
  factory with `UseSetting`, then clears SQLite connection pools and deletes the file on
  dispose ([RoomBookingAppFactory.cs:10-25](../../../tests/RoomBooking.Web.Tests/RoomBookingAppFactory.cs)).
- `Program` is the entry type the factory starts
  ([RoomBookingAppFactory.cs:8](../../../tests/RoomBooking.Web.Tests/RoomBookingAppFactory.cs)).

## Constraints

- No authentication, authorization or HTTPS redirection is configured.
- A data-model change needs the existing database file removed, because
  `EnsureCreatedAsync` does nothing when the file already has a schema.
- Shared conventions: [Principles and Patterns](Principles%20and%20Patterns.md). Owner: `@web-app`.
