using BarberApp.Application.Common.Interfaces;
using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;

namespace BarberApp.Application.TimeBlocks.Commands.UpdateTimeBlock;

public record UpdateTimeBlockCommand(int Id, DateOnly Date, TimeOnly StartTime, TimeOnly EndTime, string Reason) : IRequest<Unit>;

public class UpdateTimeBlockCommandHandler : IRequestHandler<UpdateTimeBlockCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly ISlotService _slotService;

    public UpdateTimeBlockCommandHandler(IApplicationDbContext context, ISlotService slotService)
    {
        _context = context;
        _slotService = slotService;
    }

    public async Task<Unit> Handle(UpdateTimeBlockCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.TimeBlocks.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity == null)
            throw new Exception("TimeBlock not found.");

        // Unmark previous slots
        await _slotService.UnmarkSlotsAsBlockedAsync(entity.BarberId, entity.Date, entity.StartTime, entity.EndTime, cancellationToken);

        entity.Date = request.Date;
        entity.StartTime = request.StartTime;
        entity.EndTime = request.EndTime;
        entity.Reason = request.Reason;

        // Mark new slots
        await _slotService.MarkSlotsAsBlockedAsync(entity.BarberId, entity.Date, entity.StartTime, entity.EndTime, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
