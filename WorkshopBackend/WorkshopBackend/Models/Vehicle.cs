namespace WorkshopBackend.Models;

public class Vehicle
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string RegistrationPlate { get; set; } = string.Empty;
    public DateOnly NextServiceDueDate { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
