using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Barbers.Queries.GetBarbers;

public record BarberDto(int Id, int UserId, string Name, string Email, bool IsActive);

public record GetBarbersQuery : IRequest<List<BarberDto>>;

public class GetBarbersQueryHandler : IRequestHandler<GetBarbersQuery, List<BarberDto>>
{
    private readonly IApplicationDbContext _context;

    public GetBarbersQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<BarberDto>> Handle(GetBarbersQuery request, CancellationToken cancellationToken)
    {
        return await _context.Barbers
            .AsNoTracking()
            .Include(b => b.User)
            .Select(b => new BarberDto(b.Id, b.UserId, b.User.Name, b.User.Email, b.IsActive))
            .ToListAsync(cancellationToken);
    }
}
