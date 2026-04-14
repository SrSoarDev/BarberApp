using BarberApp.Application.Common.Interfaces.Persistence;
using BarberApp.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Barbers.Commands.CreateBarber;

public record CreateBarberCommand(int UserId, List<int>? ServiceIds) : IRequest<int>;

public class CreateBarberCommandHandler : IRequestHandler<CreateBarberCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateBarberCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<int> Handle(CreateBarberCommand request, CancellationToken cancellationToken)
    {
        // Require a valid User to become a barber
        var userExists = await _context.Users.AnyAsync(u => u.Id == request.UserId, cancellationToken);
        if (!userExists)
            throw new ArgumentException("User not found.");

        var barber = new Barber
        {
            UserId = request.UserId,
            IsActive = true
        };

        if (request.ServiceIds != null && request.ServiceIds.Any())
        {
            foreach (var serviceId in request.ServiceIds)
            {
                barber.BarberServices.Add(new BarberService { Barber = barber, ServiceId = serviceId });
            }
        }

        _context.Barbers.Add(barber);
        await _context.SaveChangesAsync(cancellationToken);

        return barber.Id;
    }
}
