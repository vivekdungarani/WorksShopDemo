using Microsoft.EntityFrameworkCore;
using WorkshopBackend.Models;

namespace WorkshopBackend.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(WorkshopDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Customers.AnyAsync(cancellationToken))
            return;

        var today = DateOnly.FromDateTime(DateTime.Today);

        var c1 = new Customer { Name = "Alex Rivera", Email = "alex@example.com", Phone = "555-0101" };
        var c2 = new Customer { Name = "Jordan Lee", Email = "jordan@example.com", Phone = "555-0102" };

        db.Customers.AddRange(c1, c2);
        await db.SaveChangesAsync(cancellationToken);

        db.Vehicles.AddRange(
            new Vehicle
            {
                CustomerId = c1.Id,
                Make = "Toyota",
                Model = "Camry",
                Year = 2019,
                RegistrationPlate = "ABC-1001",
                NextServiceDueDate = today.AddDays(3),
            },
            new Vehicle
            {
                CustomerId = c1.Id,
                Make = "Honda",
                Model = "Civic",
                Year = 2021,
                RegistrationPlate = "ABC-1002",
                NextServiceDueDate = today.AddDays(14),
            },
            new Vehicle
            {
                CustomerId = c2.Id,
                Make = "Ford",
                Model = "F-150",
                Year = 2018,
                RegistrationPlate = "XYZ-2001",
                NextServiceDueDate = today.AddDays(5),
            },
            new Vehicle
            {
                CustomerId = c2.Id,
                Make = "Subaru",
                Model = "Outback",
                Year = 2020,
                RegistrationPlate = "XYZ-2002",
                NextServiceDueDate = today,
            });

        await db.SaveChangesAsync(cancellationToken);
    }
}
