using BarberApp.Application.Common.Interfaces.Persistence;
using BarberApp.Domain.Entities;
using MediatR;

namespace BarberApp.Application.Clients.Commands.CreateClient;

public record CreateClientCommand(string Name, string Phone, string? Email, int? UserId) : IRequest<int>;

public class CreateClientCommandHandler : IRequestHandler<CreateClientCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateClientCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<int> Handle(CreateClientCommand request, CancellationToken cancellationToken)
    {
        var entity = new Client
        {
            Name = request.Name,
            Phone = request.Phone,
            Email = request.Email,
            UserId = request.UserId,
            IsActive = true
        };

        _context.Clients.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
