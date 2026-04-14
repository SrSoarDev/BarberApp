using BarberApp.Application.Services;
using BarberApp.Domain.Entities;
using BarberApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BarberApp.Application.Tests.Services;

public class SlotServiceTests
{
    private BarberAppContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<BarberAppContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new BarberAppContext(options);
    }

    [Fact]
    public async Task GenerateSlotsAsync_ShouldCreate15MinIntervals()
    {
        // Arrange
        var context = GetInMemoryContext();
        var service = new SlotService(context);
        var barberId = 1;
        var date = new DateOnly(2026, 04, 15);
        var startTime = new TimeOnly(10, 0);
        var endTime = new TimeOnly(11, 0); // 1 hour -> 4 slots

        // Act
        await service.GenerateSlotsAsync(barberId, date, startTime, endTime, CancellationToken.None);

        // Assert
        var slots = await context.Slots.ToListAsync();
        Assert.Equal(4, slots.Count);
        Assert.Equal(new TimeOnly(10, 0), slots[0].StartTime);
        Assert.Equal(new TimeOnly(10, 15), slots[1].StartTime);
        Assert.Equal(new TimeOnly(10, 30), slots[2].StartTime);
        Assert.Equal(new TimeOnly(10, 45), slots[3].StartTime);
    }

    [Fact]
    public async Task MarkSlotsAsBlockedAsync_ShouldFlagSlotsAsBlocked()
    {
        // Arrange
        var context = GetInMemoryContext();
        var service = new SlotService(context);
        var barberId = 1;
        var date = new DateOnly(2026, 04, 15);
        
        context.Slots.AddRange(
            new Slot { BarberId = barberId, Date = date, StartTime = new TimeOnly(10, 0), IsBlocked = false },
            new Slot { BarberId = barberId, Date = date, StartTime = new TimeOnly(10, 15), IsBlocked = false },
            new Slot { BarberId = barberId, Date = date, StartTime = new TimeOnly(10, 30), IsBlocked = false }
        );
        await context.SaveChangesAsync();

        // Act - Block from 10:00 to 10:30 (should affect 10:00 and 10:15)
        await service.MarkSlotsAsBlockedAsync(barberId, date, new TimeOnly(10, 0), new TimeOnly(10, 30), CancellationToken.None);

        // Assert
        var slots = await context.Slots.OrderBy(s => s.StartTime).ToListAsync();
        Assert.True(slots[0].IsBlocked);
        Assert.True(slots[1].IsBlocked);
        Assert.False(slots[2].IsBlocked); // 10:30 should not be blocked
    }
}
