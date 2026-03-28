using Microsoft.EntityFrameworkCore;
using WorkshopBackend.Models;

namespace WorkshopBackend.Data;

public class WorkshopDbContext : DbContext
{
    public WorkshopDbContext(DbContextOptions<WorkshopDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(200).IsRequired();
            e.Property(c => c.Email).HasMaxLength(256);
            e.Property(c => c.Phone).HasMaxLength(64);
        });

        modelBuilder.Entity<Vehicle>(e =>
        {
            e.Property(v => v.Make).HasMaxLength(120).IsRequired();
            e.Property(v => v.Model).HasMaxLength(120).IsRequired();
            e.Property(v => v.RegistrationPlate).HasMaxLength(32).IsRequired();
            e.HasIndex(v => v.RegistrationPlate).IsUnique();
            e.HasOne(v => v.Customer)
                .WithMany(c => c.Vehicles)
                .HasForeignKey(v => v.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Booking>(e =>
        {
            e.Property(b => b.SlotIndex).IsRequired();
            // One booking per calendar day + slot index (four slots/day in app logic).
            e.HasIndex(b => new { b.BookingDate, b.SlotIndex }).IsUnique();
            e.HasOne(b => b.Vehicle)
                .WithMany(v => v.Bookings)
                .HasForeignKey(b => b.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
