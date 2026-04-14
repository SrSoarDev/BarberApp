using BarberApp.Application.Common.Interfaces;
using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;

namespace BarberApp.Application.TimeBlocks.Commands.DeleteTimeBlock;

public record DeleteTimeBlockCommand(int Id) : IRequest<Unit>;

public class DeleteTimeBlockCommandHandler : IRequestHandler<DeleteTimeBlockCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly ISlotService _slotService;

    public DeleteTimeBlockCommandHandler(IApplicationDbContext context, ISlotService slotService)
    {
        _context = context;
        _slotService = slotService;
    }

    public async Task<Unit> Handle(DeleteTimeBlockCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.TimeBlocks.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity == null)
            throw new Exception("TimeBlock not found.");

        await _slotService.UnmarkSlotsAsBlockedAsync(entity.BarberId, entity.Date, entity.StartTime, entity.EndTime, cancellationToken);
        
        entity.IsActive = false; // Soft delete

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
