using BarberApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberApp.Infrastructure.Persistence.Configurations;

public class WalkInQueueConfiguration : IEntityTypeConfiguration<WalkInQueue>
{
    public void Configure(EntityTypeBuilder<WalkInQueue> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.ClientName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.ClientPhone)
            .HasMaxLength(20);

        builder.Property(e => e.Status)
            .HasMaxLength(20)
            .IsRequired();

        builder.HasOne(e => e.Barber)
            .WithMany()
            .HasForeignKey(e => e.BarberId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
