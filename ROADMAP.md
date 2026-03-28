# What we delivered (scope)

This file summarizes **what was implemented** for the workshop exercise.

## Backend

- SQLite database with **Customer**, **Vehicle**, **Booking** entities and EF Core migrations.
- **REST API** under `/api`: customers, vehicles by customer, due-for-service window, booking availability, create booking.
- **Unique constraint** on `(BookingDate, SlotIndex)` so only one booking per slot per day.
- **Seed data** for demo when the database is empty.
- **CORS** for local Vite dev server.

## Frontend

- React app: list/filter customers, show vehicles for a customer, list vehicles due in the next week, book a slot.

## Docs

- [`DECISIONS.md`](DECISIONS.md) — assumptions, what we skipped, follow-up “double booking” scenario.
- [`README.md`](README.md) — how to run and manually test.
- [`docs/TECH_NOTES.md`](docs/TECH_NOTES.md) — short technical notes.
