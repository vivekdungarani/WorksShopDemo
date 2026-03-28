namespace WorkshopBackend.Contracts;

public record CustomerResponse(int Id, string Name, string? Email, string? Phone);

public record VehicleResponse(
    int Id,
    int CustomerId,
    string CustomerName,
    string Make,
    string Model,
    int Year,
    string RegistrationPlate,
    DateOnly NextServiceDueDate);

public record DueVehicleResponse(
    int VehicleId,
    string CustomerName,
    string Make,
    string Model,
    int Year,
    string RegistrationPlate,
    DateOnly NextServiceDueDate);

public record SlotAvailabilityDto(int Index, string Label, bool IsBooked);

public record AvailabilityResponse(DateOnly Date, IReadOnlyList<SlotAvailabilityDto> Slots);

public record CreateBookingRequest(int VehicleId, DateOnly BookingDate, int SlotIndex);

public record BookingResponse(int Id, int VehicleId, DateOnly BookingDate, int SlotIndex, string SlotLabel);
