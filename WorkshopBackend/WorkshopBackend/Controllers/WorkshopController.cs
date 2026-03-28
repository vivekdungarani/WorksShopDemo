using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkshopBackend.Contracts;
using WorkshopBackend.Data;
using WorkshopBackend.Models;

namespace WorkshopBackend.Controllers;

// Single controller: all routes under /api (e.g. /api/customers, /api/bookings).
[ApiController]
[Route("api")]
public class WorkshopController : ControllerBase
{
    private const int SlotsPerDay = 4;
    private static readonly string[] SlotLabels = { "09:00", "11:00", "14:00", "16:00" };

    private readonly WorkshopDbContext _db;

    public WorkshopController(WorkshopDbContext db) => _db = db;

    [HttpGet("customers")]
    public async Task<ActionResult<IReadOnlyList<CustomerResponse>>> GetCustomers(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var q = _db.Customers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var t = search.Trim();
            q = q.Where(c =>
                c.Name.Contains(t)
                || (c.Email != null && c.Email.Contains(t))
                || (c.Phone != null && c.Phone.Contains(t)));
        }

        var list = await q
            .OrderBy(c => c.Name)
            .Select(c => new CustomerResponse(c.Id, c.Name, c.Email, c.Phone))
            .ToListAsync(cancellationToken);

        return Ok(list);
    }

    [HttpGet("vehicles/by-customer/{customerId:int}")]
    public async Task<ActionResult<IReadOnlyList<VehicleResponse>>> GetVehiclesByCustomer(
        int customerId,
        CancellationToken cancellationToken)
    {
        if (!await _db.Customers.AsNoTracking().AnyAsync(c => c.Id == customerId, cancellationToken))
            return NotFound();

        var rows = await _db.Vehicles.AsNoTracking()
            .Where(v => v.CustomerId == customerId)
            .Join(
                _db.Customers.AsNoTracking(),
                v => v.CustomerId,
                c => c.Id,
                (v, c) => new { v, c })
            .OrderBy(x => x.v.RegistrationPlate)
            .ToListAsync(cancellationToken);

        var list = rows.Select(x => new VehicleResponse(
            x.v.Id,
            x.v.CustomerId,
            x.c.Name,
            x.v.Make,
            x.v.Model,
            x.v.Year,
            x.v.RegistrationPlate,
            x.v.NextServiceDueDate)).ToList();

        return Ok(list);
    }

    [HttpGet("vehicles/due-for-service")]
    public async Task<ActionResult<IReadOnlyList<DueVehicleResponse>>> GetDueForService(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] string? sort,
        CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var start = from ?? today;
        var end = to ?? today.AddDays(7);

        if (end < start)
            return BadRequest("`to` must be on or after `from`.");

        var joined = _db.Vehicles.AsNoTracking()
            .Where(v => v.NextServiceDueDate >= start && v.NextServiceDueDate <= end)
            .Join(
                _db.Customers.AsNoTracking(),
                v => v.CustomerId,
                c => c.Id,
                (v, c) => new { v, c });

        var ordered = string.Equals(sort, "dueDateDesc", StringComparison.OrdinalIgnoreCase)
            ? joined.OrderByDescending(x => x.v.NextServiceDueDate).ThenBy(x => x.v.RegistrationPlate)
            : joined.OrderBy(x => x.v.NextServiceDueDate).ThenBy(x => x.v.RegistrationPlate);

        var rows = await ordered.ToListAsync(cancellationToken);
        var list = rows.Select(x => new DueVehicleResponse(
            x.v.Id,
            x.c.Name,
            x.v.Make,
            x.v.Model,
            x.v.Year,
            x.v.RegistrationPlate,
            x.v.NextServiceDueDate)).ToList();

        return Ok(list);
    }

    [HttpGet("bookings/availability")]
    public async Task<ActionResult<AvailabilityResponse>> GetAvailability(
        [FromQuery] DateOnly date,
        CancellationToken cancellationToken)
    {
        var booked = await _db.Bookings.AsNoTracking()
            .Where(b => b.BookingDate == date)
            .Select(b => b.SlotIndex)
            .ToListAsync(cancellationToken);

        var set = booked.ToHashSet();
        var slots = Enumerable.Range(0, SlotsPerDay)
            .Select(i => new SlotAvailabilityDto(i, SlotLabels[i], set.Contains(i)))
            .ToList();

        return Ok(new AvailabilityResponse(date, slots));
    }

    [HttpPost("bookings")]
    public async Task<ActionResult<BookingResponse>> CreateBooking(
        [FromBody] CreateBookingRequest request,
        CancellationToken cancellationToken)
    {
        if (request.SlotIndex is < 0 or >= SlotsPerDay)
            return BadRequest($"SlotIndex must be 0..{SlotsPerDay - 1}.");

        var today = DateOnly.FromDateTime(DateTime.Today);
        if (request.BookingDate < today)
            return BadRequest("Booking date cannot be in the past.");

        if (!await _db.Vehicles.AsNoTracking().AnyAsync(v => v.Id == request.VehicleId, cancellationToken))
            return NotFound("Vehicle not found.");

        var booking = new Booking
        {
            VehicleId = request.VehicleId,
            BookingDate = request.BookingDate,
            SlotIndex = request.SlotIndex,
        };

        _db.Bookings.Add(booking);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict("That slot is already booked for this day.");
        }

        return StatusCode(
            StatusCodes.Status201Created,
            new BookingResponse(
                booking.Id,
                request.VehicleId,
                request.BookingDate,
                request.SlotIndex,
                SlotLabels[request.SlotIndex]));
    }
}
