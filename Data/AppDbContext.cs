using Microsoft.EntityFrameworkCore;
using ConveicitVehicleTracking.Models;

namespace ConveicitVehicleTracking.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){ }

    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<Position> Positions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vehicle>()
            .Property(v => v.Id)
            .ValueGeneratedNever();
            
        modelBuilder.Entity<Position>()
            .Property(p => p.Id)
            .ValueGeneratedNever();

        modelBuilder.Entity<Position>()
            .HasIndex(p => new { p.VehicleId, p.RecordedAt });

        modelBuilder.Entity<Vehicle>()
            .HasIndex(v => v.LicensePlate)
            .IsUnique();

        modelBuilder.Entity<Vehicle>()
        .HasIndex(v => v.DeviceToken)
        .IsUnique();
    }

}