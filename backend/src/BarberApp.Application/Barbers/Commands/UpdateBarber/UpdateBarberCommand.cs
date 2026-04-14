using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;

namespace BarberApp.Application.Barbers.Commands.UpdateBarber;

public record UpdateBarberCommand(int Id, bool IsActive) : IRequest<Unit>;

public class UpdateBarberCommandHandler : IRequestHandler<UpdateBarberCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateBarberCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(UpdateBarberCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Barbers.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity == null)
            throw new Exception("Barber not found.");

        entity.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
