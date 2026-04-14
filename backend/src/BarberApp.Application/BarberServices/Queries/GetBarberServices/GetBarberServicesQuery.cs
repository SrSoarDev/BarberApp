using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.BarberServices.Queries.GetBarberServices;

public record BarberServiceDto(int Id, int BarberId, string BarberName, int ServiceId, string ServiceName, decimal Price, int DurationMinutes);

public record GetBarberServicesQuery(int? BarberId = null) : IRequest<List<BarberServiceDto>>;

public class GetBarberServicesQueryHandler : IRequestHandler<GetBarberServicesQuery, List<BarberServiceDto>>
{
    private readonly IApplicationDbContext _context;

    public GetBarberServicesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<BarberServiceDto>> Handle(GetBarberServicesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.BarberServices
            .AsNoTracking()
            .Include(bs => bs.Barber).ThenInclude(b => b.User)
            .Include(bs => bs.Service)
            .AsQueryable();

        if (request.BarberId.HasValue)
        {
            query = query.Where(bs => bs.BarberId == request.BarberId.Value);
        }

        return await query
            .Select(bs => new BarberServiceDto(
                bs.Id,
                bs.BarberId,
                bs.Barber.User.Name,
                bs.ServiceId,
                bs.Service.Name,
                bs.Price,
                bs.DurationMinutes))
            .ToListAsync(cancellationToken);
    }
}
