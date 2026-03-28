// Await fetch, then read body — fetch() returns a Promise<Response>, not Response.
async function json(fetchPromise) {
  const res = await fetchPromise
  if (!res.ok) throw new Error((await res.text()) || res.statusText || `HTTP ${res.status}`)
  return res.json()
}

export function getCustomers() {
  return json(fetch('/api/customers'))
}

export function getVehiclesByCustomer(id) {
  return json(fetch(`/api/vehicles/by-customer/${id}`))
}

export function getDueForService(sort) {
  const s = sort === 'duedatedesc' ? 'dueDateDesc' : 'dueDateAsc'
  return json(fetch(`/api/vehicles/due-for-service?sort=${encodeURIComponent(s)}`))
}

export function getAvailability(dateIso) {
  return json(fetch(`/api/bookings/availability?date=${encodeURIComponent(dateIso)}`))
}

export function createBooking(body) {
  return json(
    fetch('/api/bookings', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body),
    }),
  )
}
