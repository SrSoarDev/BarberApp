using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;

namespace BarberApp.Application.Clients.Commands.UpdateClient;

public record UpdateClientCommand(int Id, string Name, string Phone, string? Email) : IRequest<Unit>;

public class UpdateClientCommandHandler : IRequestHandler<UpdateClientCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateClientCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(UpdateClientCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Clients.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity == null)
            throw new Exception("Client not found.");

        entity.Name = request.Name;
        entity.Phone = request.Phone;
        entity.Email = request.Email;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
