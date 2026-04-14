using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Users.Queries.GetUsers;

public record UserDto(int Id, string Name, string Email, string? Phone, bool IsActive);

public record GetUsersQuery : IRequest<List<UserDto>>;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, List<UserDto>>
{
    private readonly IApplicationDbContext _context;

    public GetUsersQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        return await _context.Users
            .AsNoTracking()
            .Select(u => new UserDto(u.Id, u.Name, u.Email, u.Phone, u.IsActive))
            .ToListAsync(cancellationToken);
    }
}
