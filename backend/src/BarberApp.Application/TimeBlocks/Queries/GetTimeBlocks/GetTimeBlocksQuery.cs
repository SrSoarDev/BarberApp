using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.TimeBlocks.Queries.GetTimeBlocks;

public record TimeBlockDto(int Id, int BarberId, DateOnly Date, TimeOnly StartTime, TimeOnly EndTime, string Reason, bool IsActive);

public record GetTimeBlocksQuery(int BarberId) : IRequest<List<TimeBlockDto>>;

public class GetTimeBlocksQueryHandler : IRequestHandler<GetTimeBlocksQuery, List<TimeBlockDto>>
{
    private readonly IApplicationDbContext _context;

    public GetTimeBlocksQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<TimeBlockDto>> Handle(GetTimeBlocksQuery request, CancellationToken cancellationToken)
    {
        return await _context.TimeBlocks
            .AsNoTracking()
            .Where(t => t.BarberId == request.BarberId)
            .Select(t => new TimeBlockDto(
                t.Id,
                t.BarberId,
                t.Date,
                t.StartTime,
                t.EndTime,
                t.Reason,
                t.IsActive))
            .ToListAsync(cancellationToken);
    }
}
