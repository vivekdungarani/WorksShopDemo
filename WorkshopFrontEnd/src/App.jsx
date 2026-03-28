// Single-page UI: customers (+ filter), due-for-service list, booking (date + slot buttons).
import { useEffect, useState } from 'react'
import {
  createBooking,
  getAvailability,
  getCustomers,
  getDueForService,
  getVehiclesByCustomer,
} from './api.js'

function todayIso() {
  const d = new Date()
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`
}

export default function App() {
  const [search, setSearch] = useState('')
  const [allCustomers, setAllCustomers] = useState([])
  const [pickId, setPickId] = useState(null)
  const [vehicles, setVehicles] = useState([])
  const [dueSort, setDueSort] = useState('duedateasc')
  const [due, setDue] = useState([])
  const [err, setErr] = useState(null)

  const [bookCustomer, setBookCustomer] = useState('')
  const [bookVehicle, setBookVehicle] = useState('')
  const [bookVehicles, setBookVehicles] = useState([])
  const [bookDate, setBookDate] = useState(todayIso)
  const [slots, setSlots] = useState(null)
  const [bookMsg, setBookMsg] = useState(null)

  const q = search.trim().toLowerCase()
  const customers = q
    ? allCustomers.filter(
        (c) =>
          c.name.toLowerCase().includes(q) ||
          (c.email && c.email.toLowerCase().includes(q)) ||
          (c.phone && c.phone.includes(q)),
      )
    : allCustomers

  useEffect(() => {
    getCustomers()
      .then(setAllCustomers)
      .catch((e) => setErr(e.message))
  }, [])

  useEffect(() => {
    getDueForService(dueSort)
      .then(setDue)
      .catch((e) => setErr(e.message))
  }, [dueSort])

  useEffect(() => {
    if (pickId == null) {
      setVehicles([])
      return
    }
    getVehiclesByCustomer(Number(pickId)).then(setVehicles).catch(() => setVehicles([]))
  }, [pickId])

  useEffect(() => {
    if (!bookCustomer) {
      setBookVehicles([])
      setBookVehicle('')
      return
    }
    getVehiclesByCustomer(Number(bookCustomer))
      .then((list) => {
        setBookVehicles(list)
        const first = list[0]?.id
        setBookVehicle((prev) => {
          const pid = Number(prev)
          if (first != null && list.some((v) => v.id === pid)) return prev
          return first != null ? String(first) : ''
        })
      })
      .catch(() => {
        setBookVehicles([])
        setBookVehicle('')
      })
  }, [bookCustomer])

  useEffect(() => {
    getAvailability(bookDate).then(setSlots).catch(() => setSlots(null))
  }, [bookDate])

  async function book(slotIndex) {
    if (!bookVehicle) return
    setBookMsg(null)
    try {
      await createBooking({
        vehicleId: Number(bookVehicle),
        bookingDate: bookDate,
        slotIndex,
      })
      setBookMsg('Booked.')
      setSlots(await getAvailability(bookDate))
      setDue(await getDueForService(dueSort))
    } catch (e) {
      setBookMsg(e.message)
    }
  }

  return (
    <div className="wrap">
      <header>
        <h1>Workshop</h1>
        <p className="sub">SQLite + ASP.NET Core API, React UI.</p>
      </header>

      {err && <p className="err">{err}</p>}

      <section>
        <h2>Customers</h2>
        <div className="row">
          <input
            type="text"
            placeholder="Filter list…"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
        </div>
        <table>
          <thead>
            <tr>
              <th>Name</th>
              <th>Contact</th>
              <th />
            </tr>
          </thead>
          <tbody>
            {customers.map((c) => (
              <tr key={c.id} className={pickId === c.id ? 'hi' : ''}>
                <td>{c.name}</td>
                <td>{c.email || c.phone || '—'}</td>
                <td>
                  <button type="button" onClick={() => setPickId(pickId === c.id ? null : c.id)}>
                    {pickId === c.id ? 'Hide' : 'Vehicles'}
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        {pickId != null && (
          <div className="box">
            <h3>Vehicles</h3>
            <table>
              <thead>
                <tr>
                  <th>Plate</th>
                  <th>Car</th>
                  <th>Due</th>
                </tr>
              </thead>
              <tbody>
                {vehicles.map((v) => (
                  <tr key={v.id}>
                    <td>{v.registrationPlate}</td>
                    <td>
                      {v.make} {v.model}
                    </td>
                    <td>{v.nextServiceDueDate}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>

      <section>
        <h2>Due (next 7 days)</h2>
        <label>
          Sort{' '}
          <select value={dueSort} onChange={(e) => setDueSort(e.target.value)}>
            <option value="duedateasc">Soonest</option>
            <option value="duedatedesc">Latest</option>
          </select>
        </label>
        <table>
          <thead>
            <tr>
              <th>Customer</th>
              <th>Plate</th>
              <th>Car</th>
              <th>Due</th>
            </tr>
          </thead>
          <tbody>
            {due.map((r) => (
              <tr key={r.vehicleId}>
                <td>{r.customerName}</td>
                <td>{r.registrationPlate}</td>
                <td>
                  {r.make} {r.model}
                </td>
                <td>{r.nextServiceDueDate}</td>
              </tr>
            ))}
          </tbody>
        </table>
        {due.length === 0 && <p className="muted">None in range.</p>}
      </section>

      <section>
        <h2>Book a slot</h2>
        <p className="muted">09:00 · 11:00 · 14:00 · 16:00 — one booking per slot.</p>
        <div className="grid">
          <label>
            Customer
            <select value={bookCustomer} onChange={(e) => setBookCustomer(e.target.value)}>
              <option value="">—</option>
              {allCustomers.map((c) => (
                <option key={c.id} value={c.id}>
                  {c.name}
                </option>
              ))}
            </select>
          </label>
          <label>
            Vehicle
            <select
              value={bookVehicle}
              onChange={(e) => setBookVehicle(e.target.value)}
              disabled={!bookCustomer}
            >
              {bookVehicles.map((v) => (
                <option key={v.id} value={v.id}>
                  {v.registrationPlate}
                </option>
              ))}
            </select>
          </label>
          <label>
            Date
            <input type="date" min={todayIso()} value={bookDate} onChange={(e) => setBookDate(e.target.value)} />
          </label>
        </div>
        {slots && (
          <div className="slots">
            {slots.slots.map((s) => (
              <button
                key={s.index}
                type="button"
                className={s.isBooked ? 'taken' : ''}
                disabled={s.isBooked || !bookVehicle}
                onClick={() => book(s.index)}
              >
                {s.label}
                {s.isBooked ? ' (taken)' : ''}
              </button>
            ))}
          </div>
        )}
        {bookMsg && <p className={bookMsg === 'Booked.' ? 'ok' : 'err'}>{bookMsg}</p>}
      </section>
    </div>
  )
}
