using BarberApp.Application.Appointments.Commands.CreateAppointment;
using BarberApp.Domain.Entities;
using BarberApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BarberApp.Application.Tests.Appointments;

public class CreateAppointmentCommandHandlerTests
{
    private BarberAppContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<BarberAppContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new BarberAppContext(options);
    }

    [Fact]
    public async Task Handle_WithValidSlots_ShouldCreateAppointmentAndOccupySlots()
    {
        // Arrange
        var context = GetInMemoryContext();
        var handler = new CreateAppointmentCommandHandler(context);
        
        var barberId = 1;
        var serviceId = 10;
        var date = new DateOnly(2026, 05, 01);
        var startDateTime = new DateTime(2026, 05, 01, 10, 0, 0);
        
        // Barber has the service for 30 minutes (requires two 15min slots)
        context.BarberServices.Add(new BarberService { BarberId = barberId, ServiceId = serviceId, DurationMinutes = 30, IsActive = true });
        
        // Slots are available
        context.Slots.AddRange(
            new Slot { BarberId = barberId, Date = date, StartTime = new TimeOnly(10, 0), IsOccupied = false },
            new Slot { BarberId = barberId, Date = date, StartTime = new TimeOnly(10, 15), IsOccupied = false }
        );
        await context.SaveChangesAsync();

        var command = new CreateAppointmentCommand(barberId, 5, serviceId, startDateTime);

        // Act
        var appointmentId = await handler.Handle(command, CancellationToken.None);

        // Assert
        var appointment = await context.Appointments.Include(a => a.AppointmentSlots).FirstOrDefaultAsync(a => a.Id == appointmentId);
        var slots = await context.Slots.OrderBy(s => s.StartTime).ToListAsync();
        
        Assert.NotNull(appointment);
        Assert.Equal(2, appointment.AppointmentSlots.Count);
        Assert.True(slots[0].IsOccupied);
        Assert.True(slots[1].IsOccupied);
    }

    [Fact]
    public async Task Handle_WithOccupiedSlots_ShouldThrowException()
    {
        // Arrange
        var context = GetInMemoryContext();
        var handler = new CreateAppointmentCommandHandler(context);
        
        var barberId = 1;
        var serviceId = 10;
        var date = new DateOnly(2026, 05, 01);
        var startDateTime = new DateTime(2026, 05, 01, 10, 0, 0);
        
        // Barber service takes 45 mins (needs 3 slots)
        context.BarberServices.Add(new BarberService { BarberId = barberId, ServiceId = serviceId, DurationMinutes = 45, IsActive = true });
        
        context.Slots.AddRange(
            new Slot { BarberId = barberId, Date = date, StartTime = new TimeOnly(10, 0), IsOccupied = false },
            new Slot { BarberId = barberId, Date = date, StartTime = new TimeOnly(10, 15), IsOccupied = true }, // Occupied!
            new Slot { BarberId = barberId, Date = date, StartTime = new TimeOnly(10, 30), IsOccupied = false }
        );
        await context.SaveChangesAsync();

        var command = new CreateAppointmentCommand(barberId, 5, serviceId, startDateTime);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => handler.Handle(command, CancellationToken.None));
    }
}
