using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodDelivery.Infrastructure.EfCore.Configurations;

/// <summary>
/// Конфигурация EF Core для сущности <see cref="Restaurant"/>.
/// </summary>
public sealed class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(r => r.Address)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(r => r.Rating)
            .HasPrecision(3, 1);
    }
}
