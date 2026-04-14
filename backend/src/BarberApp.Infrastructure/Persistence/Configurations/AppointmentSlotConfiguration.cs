using BarberApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberApp.Infrastructure.Persistence.Configurations;

public class AppointmentSlotConfiguration : IEntityTypeConfiguration<AppointmentSlot>
{
    public void Configure(EntityTypeBuilder<AppointmentSlot> builder)
    {
        builder.HasKey(e => new { e.AppointmentId, e.SlotId });

        builder.HasOne(e => e.Appointment)
            .WithMany(e => e.AppointmentSlots)
            .HasForeignKey(e => e.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Slot)
            .WithMany(e => e.AppointmentSlots)
            .HasForeignKey(e => e.SlotId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
