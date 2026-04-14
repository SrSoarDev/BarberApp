using BarberApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberApp.Infrastructure.Persistence.Configurations;

public class SlotConfiguration : IEntityTypeConfiguration<Slot>
{
    public void Configure(EntityTypeBuilder<Slot> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Date)
            .IsRequired();

        builder.Property(e => e.StartTime)
            .IsRequired();

        builder.HasIndex(e => new { e.BarberId, e.Date, e.StartTime })
            .IsUnique();

        builder.HasOne(e => e.Barber)
            .WithMany()
            .HasForeignKey(e => e.BarberId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
