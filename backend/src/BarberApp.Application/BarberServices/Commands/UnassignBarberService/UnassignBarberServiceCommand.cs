using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;

namespace BarberApp.Application.BarberServices.Commands.UnassignBarberService;

public record UnassignBarberServiceCommand(int Id) : IRequest<Unit>;

public class UnassignBarberServiceCommandHandler : IRequestHandler<UnassignBarberServiceCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UnassignBarberServiceCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(UnassignBarberServiceCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.BarberServices.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity == null)
            throw new Exception("BarberService not found.");

        entity.IsActive = false;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
