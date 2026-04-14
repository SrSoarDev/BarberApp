using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Queue.Queries.GetQueueByBarber;

public record QueueEntryDto(int Id, string ClientName, string? ClientPhone, DateTime ArrivalTime, string Status);

public record GetQueueByBarberQuery(int BarberId) : IRequest<List<QueueEntryDto>>;

public class GetQueueByBarberQueryHandler : IRequestHandler<GetQueueByBarberQuery, List<QueueEntryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetQueueByBarberQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<QueueEntryDto>> Handle(GetQueueByBarberQuery request, CancellationToken cancellationToken)
    {
        return await _context.WalkInQueue
            .AsNoTracking()
            .Where(q => q.BarberId == request.BarberId && q.Status == "Waiting")
            .OrderBy(q => q.ArrivalTime)
            .Select(q => new QueueEntryDto(
                q.Id,
                q.ClientName,
                q.ClientPhone,
                q.ArrivalTime,
                q.Status))
            .ToListAsync(cancellationToken);
    }
}
