namespace WorkshopBackend.Models;

public class Booking
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
    public DateOnly BookingDate { get; set; }
    public int SlotIndex { get; set; }
}
