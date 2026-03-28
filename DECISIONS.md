# Decisions (timeboxed spike)

**Constraint:** Simplicity / readability — one API controller, straight SQL via EF + SQLite, minimal React.

**Assumptions:** “Due for service” = `NextServiceDueDate` in the next 7 days (server local date). Four fixed slots/day (indices 0–3). No auth.

**Skipped:** Editing data, automated tests, fancy UI.

**Weakest area:** No automated tests; booking correctness relies on the DB unique index on `(BookingDate, SlotIndex)`.

**Double-booking bug (follow-up):** Check `Bookings` + that index and `POST /api/bookings`; reproduce with two POSTs same date/slot; keep the constraint and add tests later if needed.
