# Automotive Workshop

**Repository:** [github.com/vivekdungarani/WorksShopDemo](https://github.com/vivekdungarani/WorksShopDemo)

## What we built

- **Backend:** ASP.NET Core Web API, **SQLite** + Entity Framework Core, **integer** auto-increment IDs.
- **API:** One controller under `/api` — customers (optional search), vehicles by customer, vehicles due for service (next 7 days, sortable), booking availability, create booking. **Four slots per day**; duplicate slot/day blocked in the database (unique index).
- **Frontend:** React (Vite) single page — filter customers, expand vehicles, due list, book a slot by date.
- **Extra:** [`DECISIONS.md`](DECISIONS.md) (assumptions & follow-up scenario), [`docs/TECH_NOTES.md`](docs/TECH_NOTES.md) (wiring). Optional screenshots: [`docs/screenshots/`](docs/screenshots/).

## How to run and test

**Prerequisites:** .NET 8 SDK, Node.js.

1. **API** (leave running):

   ```bash
   cd WorkshopBackend/WorkshopBackend
   dotnet run
   ```

   Uses the URL in `Properties/launchSettings.json` (often **http://localhost:5171**). Swagger is available in Development. On startup: migrations apply and sample data seeds if the DB is empty (`workshop.db` next to the project).

2. **UI:**

   ```bash
   cd WorkshopFrontEnd
   npm install
   npm run dev
   ```

   Open the URL Vite prints (usually **http://localhost:5173**). The dev server **proxies `/api`** to the backend (`vite.config.js`).

**Manual checks:** List customers → open vehicles → check “Due” table → pick customer/vehicle/date → book a free slot; try booking the same slot again (should fail). You can also call the API from Swagger.

## Screenshots (optional)
