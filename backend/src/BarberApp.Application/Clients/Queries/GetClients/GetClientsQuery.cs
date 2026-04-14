using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Clients.Queries.GetClients;

public record ClientDto(int Id, string Name, string Phone, string? Email, int? UserId, int NoShowCount, bool IsBlocked);

public record GetClientsQuery : IRequest<List<ClientDto>>;

public class GetClientsQueryHandler : IRequestHandler<GetClientsQuery, List<ClientDto>>
{
    private readonly IApplicationDbContext _context;

    public GetClientsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<ClientDto>> Handle(GetClientsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Clients
            .AsNoTracking()
            .Select(c => new ClientDto(c.Id, c.Name, c.Phone, c.Email, c.UserId, c.NoShowCount, c.IsBlocked))
            .ToListAsync(cancellationToken);
    }
}
