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
        var date = new DateTime(2025, 05, 10); // Suppose it's a Thursday

        context.Schedules.Add(new Schedule
        {
            Id = 1,
            BarberId = barberId,
            Date = DateOnly.FromDateTime(date),
            StartTime = new TimeOnly(9, 0, 0),
            EndTime = new TimeOnly(11, 0, 0),
            IsActive = true
        });

        // Add a break between 10:00 and 10:30
        context.TimeBlocks.Add(new TimeBlock
        {
            Id = 1,
            BarberId = barberId,
            Date = DateOnly.FromDateTime(date),
            StartTime = new TimeOnly(10, 0, 0), // 10:00 AM
            EndTime = new TimeOnly(10, 30, 0), // 10:30 AM
            Reason = "Break",
            IsActive = true
        });

        await context.SaveChangesAsync();

        // Act
        var slots = await service.GetAvailableSlotsAsync(barberId, date, CancellationToken.None);

        // Assert
        // Expected slots: 
        // 09:00, 09:15, 09:30, 09:45
        // (10:00 - 10:30 blocked)
        // 10:30, 10:45
        Assert.Equal(6, slots.Count);
        
        Assert.Contains(new TimeSpan(9, 0, 0), slots);
        Assert.Contains(new TimeSpan(9, 15, 0), slots);
        Assert.Contains(new TimeSpan(9, 30, 0), slots);
        Assert.Contains(new TimeSpan(9, 45, 0), slots);
        Assert.Contains(new TimeSpan(10, 30, 0), slots);
        Assert.Contains(new TimeSpan(10, 45, 0), slots);

        Assert.DoesNotContain(new TimeSpan(10, 0, 0), slots);
        Assert.DoesNotContain(new TimeSpan(10, 15, 0), slots);
    }
}
