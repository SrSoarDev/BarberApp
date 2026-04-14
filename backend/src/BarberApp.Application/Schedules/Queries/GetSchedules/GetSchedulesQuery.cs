using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Schedules.Queries.GetSchedules;

public record ScheduleDto(int Id, int BarberId, string BarberName, DateOnly Date, TimeOnly StartTime, TimeOnly EndTime, bool IsActive);

public record GetSchedulesQuery(int BarberId) : IRequest<List<ScheduleDto>>;

public class GetSchedulesQueryHandler : IRequestHandler<GetSchedulesQuery, List<ScheduleDto>>
{
    private readonly IApplicationDbContext _context;

    public GetSchedulesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<ScheduleDto>> Handle(GetSchedulesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Schedules
            .AsNoTracking()
            .Include(s => s.Barber)
            .ThenInclude(b => b.User)
            .Where(s => s.BarberId == request.BarberId)
            .Select(s => new ScheduleDto(
                s.Id, 
                s.BarberId, 
                s.Barber.User.Name, 
                s.Date, 
                s.StartTime, 
                s.EndTime, 
                s.IsActive))
            .ToListAsync(cancellationToken);
    }
}
