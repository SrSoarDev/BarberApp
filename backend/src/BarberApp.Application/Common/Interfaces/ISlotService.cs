using BarberApp.Domain.Entities;

namespace BarberApp.Application.Common.Interfaces;

public interface ISlotService
{
    Task GenerateSlotsAsync(int barberId, DateOnly date, TimeOnly startTime, TimeOnly endTime, CancellationToken cancellationToken);
    Task DeleteSlotsAsync(int barberId, DateOnly date, CancellationToken cancellationToken);
}
