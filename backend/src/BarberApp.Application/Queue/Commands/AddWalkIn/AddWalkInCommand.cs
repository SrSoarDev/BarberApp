using BarberApp.Application.Common.Interfaces.Persistence;
using BarberApp.Domain.Entities;
using MediatR;

namespace BarberApp.Application.Queue.Commands.AddWalkIn;

public record AddWalkInCommand(int BarberId, string ClientName, string? ClientPhone) : IRequest<int>;

public class AddWalkInCommandHandler : IRequestHandler<AddWalkInCommand, int>
{
    private readonly IApplicationDbContext _context;

    public AddWalkInCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<int> Handle(AddWalkInCommand request, CancellationToken cancellationToken)
    {
        var walkIn = new WalkInQueue
        {
            BarberId = request.BarberId,
            ClientName = request.ClientName,
            ClientPhone = request.ClientPhone,
            ArrivalTime = DateTime.UtcNow,
            Status = "Waiting"
        };

        _context.WalkInQueue.Add(walkIn);
        await _context.SaveChangesAsync(cancellationToken);

        return walkIn.Id;
    }
}
