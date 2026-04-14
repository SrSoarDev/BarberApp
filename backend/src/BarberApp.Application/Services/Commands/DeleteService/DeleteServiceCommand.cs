using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;

namespace BarberApp.Application.Services.Commands.DeleteService;

public record DeleteServiceCommand(int Id) : IRequest<Unit>;

public class DeleteServiceCommandHandler : IRequestHandler<DeleteServiceCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public DeleteServiceCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(DeleteServiceCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Services
            .FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity == null)
            throw new Exception("Service not found.");

        entity.IsActive = false;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
