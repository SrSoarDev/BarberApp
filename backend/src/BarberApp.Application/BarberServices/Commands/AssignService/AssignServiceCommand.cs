using BarberApp.Application.Common.Interfaces.Persistence;
using BarberApp.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.BarberServices.Commands.AssignService;

public record AssignServiceCommand(int BarberId, int ServiceId, decimal Price, int DurationMinutes) : IRequest<int>;

public class AssignServiceCommandHandler : IRequestHandler<AssignServiceCommand, int>
{
    private readonly IApplicationDbContext _context;

    public AssignServiceCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<int> Handle(AssignServiceCommand request, CancellationToken cancellationToken)
    {
        var existing = await _context.BarberServices
            .FirstOrDefaultAsync(bs => bs.BarberId == request.BarberId && bs.ServiceId == request.ServiceId, cancellationToken);
            
        if (existing != null)
        {
            if (existing.IsActive) throw new Exception("Service already assigned to this barber.");
            
            // Reactivate
            existing.IsActive = true;
            existing.Price = request.Price;
            existing.DurationMinutes = request.DurationMinutes;
            await _context.SaveChangesAsync(cancellationToken);
            return existing.Id;
        }

        var entity = new BarberService
        {
            BarberId = request.BarberId,
            ServiceId = request.ServiceId,
            Price = request.Price,
            DurationMinutes = request.DurationMinutes,
            IsActive = true
        };

        _context.BarberServices.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
