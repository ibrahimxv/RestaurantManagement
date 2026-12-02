using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantManagement.Entity.Entities;

namespace RestaurantManagement.DataAccess.Configurations;

public class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Name).IsRequired().HasMaxLength(100);
        builder.Property(r => r.Address).IsRequired().HasMaxLength(200);
        builder.Property(r => r.PhoneNumber).IsRequired().HasMaxLength(20);
        builder.Property(r => r.CreatedAt).IsRequired().HasDefaultValueSql("GETDATE()");
        builder.Property(r => r.IsActive).IsRequired().HasDefaultValue(true);
    }
}
