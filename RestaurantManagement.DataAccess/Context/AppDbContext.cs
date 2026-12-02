using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Entity.Entities;

namespace RestaurantManagement.DataAccess.Context;

public class AppDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlServer(("Server=IBO\\SQLEXPRESS;Database=FlightReservationDb;TrustServerCertificate=true;Trusted_Connection=True"));
    }
    public DbSet<Restaurant> Restaurants { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
