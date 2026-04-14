using BarberApp.Application.Common.Interfaces;
using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;

namespace BarberApp.Application.Schedules.Commands.DeleteSchedule;

public record DeleteScheduleCommand(int Id) : IRequest<Unit>;

public class DeleteScheduleCommandHandler : IRequestHandler<DeleteScheduleCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly ISlotService _slotService;

    public DeleteScheduleCommandHandler(IApplicationDbContext context, ISlotService slotService)
    {
        _context = context;
        _slotService = slotService;
    }

    public async Task<Unit> Handle(DeleteScheduleCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Schedules.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity == null)
            throw new Exception("Schedule not found.");

        // Delete associated slots
        await _slotService.DeleteSlotsAsync(entity.BarberId, entity.Date, cancellationToken);

        _context.Schedules.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
