using BarberApp.Application.Common.Interfaces;
using BarberApp.Application.Common.Interfaces.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Services;

public class AvailabilityService : IAvailabilityService
{
    private readonly IApplicationDbContext _context;

    public AvailabilityService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TimeOnly>> GetAvailableSlotsAsync(int barberId, DateOnly date, CancellationToken cancellationToken)
    {
        // Get all slots for the barber on that date that are NOT occupied and NOT blocked
        var availableSlots = await _context.Slots
            .AsNoTracking()
            .Where(s => s.BarberId == barberId && 
                        s.Date == date && 
                        !s.IsOccupied && 
                        !s.IsBlocked)
            .OrderBy(s => s.StartTime)
            .Select(s => s.StartTime)
            .ToListAsync(cancellationToken);

        return availableSlots;
    }
}
