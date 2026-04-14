using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Services.Queries.GetServices;

public record ServiceDto(int Id, string Name, bool IsActive);

public record GetServicesQuery : IRequest<List<ServiceDto>>;

public class GetServicesQueryHandler : IRequestHandler<GetServicesQuery, List<ServiceDto>>
{
    private readonly IApplicationDbContext _context;

    public GetServicesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<ServiceDto>> Handle(GetServicesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Services
            .AsNoTracking()
            .Select(s => new ServiceDto(s.Id, s.Name, s.IsActive))
            .ToListAsync(cancellationToken);
    }
}
