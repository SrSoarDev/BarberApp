using BarberApp.Application.Common.Interfaces.Persistence;
using BarberApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly BarberAppContext _context;

    public UserRepository(BarberAppContext context)
    {
        _context = context;
    }

    public async Task<User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await _context.Users
            .Include(u => u.Roles) // Include roles for JWT claims
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }
}
