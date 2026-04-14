using BarberApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberApp.Infrastructure.Persistence.Configurations;

public class TimeBlockConfiguration : IEntityTypeConfiguration<TimeBlock>
{
    public void Configure(EntityTypeBuilder<TimeBlock> builder)
    {
        builder.HasKey(tb => tb.Id);

        builder.HasOne(tb => tb.Barber)
            .WithMany(b => b.TimeBlocks)
            .HasForeignKey(tb => tb.BarberId);

        builder.Property(tb => tb.Reason)
            .HasMaxLength(255);

        builder.Property(tb => tb.IsActive)
            .HasDefaultValue(true);
    }
}
