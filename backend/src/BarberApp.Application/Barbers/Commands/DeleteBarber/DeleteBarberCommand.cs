using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;

namespace BarberApp.Application.Barbers.Commands.DeleteBarber;

public record DeleteBarberCommand(int Id) : IRequest<Unit>;

public class DeleteBarberCommandHandler : IRequestHandler<DeleteBarberCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public DeleteBarberCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(DeleteBarberCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Barbers.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity == null)
            throw new Exception("Barber not found.");

        entity.IsActive = false;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
