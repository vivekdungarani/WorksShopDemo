# Technical notes (lightweight)

## Backend

- **ASP.NET Core** hosts JSON under `/api/*` from `WorkshopController`.
- **EF Core + SQLite** (`workshop.db`): `Customer` → `Vehicle` → `Booking`. Integer IDs, identity columns.
- **Unique index** on `Bookings(BookingDate, SlotIndex)` enforces at most one booking per slot per day (see `WorkshopDbContext`).
- **Startup:** `Program.cs` runs migrations then `DbSeeder` if the DB is empty.
- **CORS:** dev origins for Vite (`localhost:5173`).

## Frontend

- **Vite** dev server; **`/api` proxied** to the backend URL in `vite.config.js`.
- **`api.js`:** wraps `fetch`; must `await` the promise before reading `Response` body.
- **State:** load customers once; filter client-side; load “due” list when sort changes; availability when date changes.
