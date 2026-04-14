using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;

namespace BarberApp.Application.BarberServices.Commands.UpdateBarberService;

public record UpdateBarberServiceCommand(int Id, decimal Price, int DurationMinutes) : IRequest<Unit>;

public class UpdateBarberServiceCommandHandler : IRequestHandler<UpdateBarberServiceCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateBarberServiceCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(UpdateBarberServiceCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.BarberServices.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity == null)
            throw new Exception("BarberService not found.");

        entity.Price = request.Price;
        entity.DurationMinutes = request.DurationMinutes;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
