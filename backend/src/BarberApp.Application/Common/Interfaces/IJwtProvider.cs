using BarberApp.Domain.Entities;

namespace BarberApp.Application.Common.Interfaces;

public interface IJwtProvider
{
    string GenerateToken(User user);
}
