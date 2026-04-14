using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Services.Commands.UpdateService;

public record UpdateServiceCommand(int Id, string Name) : IRequest<Unit>;

public class UpdateServiceCommandHandler : IRequestHandler<UpdateServiceCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateServiceCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(UpdateServiceCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Services
            .FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity == null)
            throw new Exception("Service not found.");

        entity.Name = request.Name;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
