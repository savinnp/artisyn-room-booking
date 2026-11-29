# Containers

- [Web App](Web%20App.md) - The Web App container — one ASP.NET Core process that serves the schedule page and the HTTP API, enforces the booking rules and owns all database access.
- [Database](Database.md) - The Database container — one SQLite file holding rooms and bookings, written only by the Web App, created from the EF Core model on first start.
