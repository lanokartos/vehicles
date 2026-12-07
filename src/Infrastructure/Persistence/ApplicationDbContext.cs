using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Domain.Vehicles;

namespace Infrastructure;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
    : DbContext(options)
{
    public DbSet<Vehicle> Vehicles { get; init; }
    public DbSet<Category> Categories { get; init; }
    public DbSet<VehicleCategory> VehicleCategories { get; init; }
    public DbSet<VehicleImage> VehicleImages { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}