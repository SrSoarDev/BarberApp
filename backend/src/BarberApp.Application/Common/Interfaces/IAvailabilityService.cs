namespace BarberApp.Application.Common.Interfaces;

public interface IAvailabilityService
{
    Task<List<TimeOnly>> GetAvailableSlotsAsync(int barberId, DateOnly date, CancellationToken cancellationToken);
}
