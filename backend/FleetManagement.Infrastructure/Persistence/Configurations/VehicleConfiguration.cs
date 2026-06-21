using FleetManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FleetManagement.Infrastructure.Persistence.Configurations;

public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("Vehicles");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Make).IsRequired().HasMaxLength(60);
        builder.Property(v => v.Model).IsRequired().HasMaxLength(60);
        builder.Property(v => v.Color).IsRequired().HasMaxLength(40);

        builder.Property(v => v.Vin).IsRequired().HasMaxLength(17);
        builder.HasIndex(v => v.Vin).IsUnique();

        // Persist enums as strings so the database is self-describing in a viewer.
        builder.Property(v => v.VehicleType).HasConversion<string>().HasMaxLength(20);
        builder.Property(v => v.FuelType).HasConversion<string>().HasMaxLength(20);
        builder.Property(v => v.Status).HasConversion<string>().HasMaxLength(20);

        builder.Property(v => v.Price).HasColumnType("decimal(18,2)");
    }
}
