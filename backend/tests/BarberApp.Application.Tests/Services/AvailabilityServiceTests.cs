using BarberApp.Application.Services;
using BarberApp.Domain.Entities;
using BarberApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BarberApp.Application.Tests.Services;

public class AvailabilityServiceTests
{
    private BarberAppContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<BarberAppContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new BarberAppContext(options);
    }

    [Fact]
    public async Task GetAvailableSlotsAsync_ShouldReturn15MinBlocks_ExcludingTimeBlocks()
    {
        // Arrange
        var context = GetInMemoryContext();
        var service = new AvailabilityService(context);

        var barberId = 1;
        var date = new DateOnly(2025, 05, 10); // Suppose it's a Thursday

        // Add slots for 9:00 to 11:00 (8 slots)
        for(int i = 0; i < 8; i++)
        {
            var isBlocked = (i == 4 || i == 5); // 10:00 and 10:15
            context.Slots.Add(new Slot
            {
                BarberId = barberId,
                Date = date,
                StartTime = new TimeOnly(9, 0).AddMinutes(i * 15),
                IsBlocked = isBlocked,
                IsOccupied = false
            });
        }

        await context.SaveChangesAsync();

        // Act
        var slots = await service.GetAvailableSlotsAsync(barberId, date, CancellationToken.None);

        // Assert
        // Expected slots: 
        // 09:00, 09:15, 09:30, 09:45
        // (10:00 - 10:30 blocked)
        // 10:30, 10:45
        Assert.Equal(6, slots.Count);
        
        Assert.Contains(new TimeOnly(9, 0, 0), slots);
        Assert.Contains(new TimeOnly(9, 15, 0), slots);
        Assert.Contains(new TimeOnly(9, 30, 0), slots);
        Assert.Contains(new TimeOnly(9, 45, 0), slots);
        Assert.Contains(new TimeOnly(10, 30, 0), slots);
        Assert.Contains(new TimeOnly(10, 45, 0), slots);

        Assert.DoesNotContain(new TimeOnly(10, 0, 0), slots);
        Assert.DoesNotContain(new TimeOnly(10, 15, 0), slots);
    }
}
