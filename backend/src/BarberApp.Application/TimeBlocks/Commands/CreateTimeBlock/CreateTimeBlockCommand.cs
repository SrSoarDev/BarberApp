using BarberApp.Application.Common.Interfaces.Persistence;
using BarberApp.Domain.Entities;
using MediatR;

namespace BarberApp.Application.TimeBlocks.Commands.CreateTimeBlock;

public record CreateTimeBlockCommand(int BarberId, DateOnly Date, TimeOnly StartTime, TimeOnly EndTime, string Reason) : IRequest<int>;

public class CreateTimeBlockCommandHandler : IRequestHandler<CreateTimeBlockCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateTimeBlockCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<int> Handle(CreateTimeBlockCommand request, CancellationToken cancellationToken)
    {
        var timeBlock = new TimeBlock
        {
            BarberId = request.BarberId,
            Date = request.Date,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Reason = request.Reason,
            IsActive = true
        };

        _context.TimeBlocks.Add(timeBlock);
        await _context.SaveChangesAsync(cancellationToken);

        return timeBlock.Id;
    }
}
