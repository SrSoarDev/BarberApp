using BarberApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberApp.Infrastructure.Persistence.Configurations;

public class BarberServiceConfiguration : IEntityTypeConfiguration<BarberService>
{
    public void Configure(EntityTypeBuilder<BarberService> builder)
    {
        builder.HasKey(bs => bs.Id);

        builder.HasOne(bs => bs.Barber)
            .WithMany(b => b.BarberServices)
            .HasForeignKey(bs => bs.BarberId);

        builder.HasOne(bs => bs.Service)
            .WithMany(s => s.BarberServices)
            .HasForeignKey(bs => bs.ServiceId);

        builder.Property(bs => bs.Price)
            .HasColumnType("decimal(10,2)");

        builder.Property(bs => bs.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(bs => new { bs.BarberId, bs.ServiceId })
            .IsUnique();
    }
}
