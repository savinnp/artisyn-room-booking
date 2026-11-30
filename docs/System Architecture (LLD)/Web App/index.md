# Web App

- [Web App — Component Overview](00%20Overview.md) - The components inside the Web App container, what each owns, how a request moves between them, and which doc covers each one.
- [Booking Rules](Booking%20Rules.md) - The domain library's entities and the BookingRules checks every new booking must pass, with their order, error codes and messages.
- [Booking Service](Booking%20Service.md) - BookingService, the one place the UI and the HTTP API read and change rooms and bookings, including the write transaction that keeps new bookings from overlapping or breaking the minimum gap.
- [HTTP API](HTTP%20API.md) - The four /api endpoints, their request and response shapes, input checks and ProblemDetails errors, and how they map to BookingService.
- [Day Schedule UI](Day%20Schedule%20UI.md) - The Blazor Interactive Server UI — the one-day schedule page, its layout, day navigation, booking form, delete action and page shell.
- [Hosting and Configuration](Hosting%20and%20Configuration.md) - How Program.cs composes the Web App — service registration, schema creation at startup, the request pipeline, configuration keys and local run settings.
- [Web App Principles and Patterns](Principles%20and%20Patterns.md) - The implemented patterns shared by the Web App's components — office-local time, invariant culture, error shape, one context per operation, layered validation and a single source for limits.
