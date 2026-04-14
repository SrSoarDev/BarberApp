using BarberApp.Application.Common.Interfaces;
using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;

namespace BarberApp.Application.Schedules.Commands.UpdateSchedule;

public record UpdateScheduleCommand(int Id, TimeOnly StartTime, TimeOnly EndTime) : IRequest<Unit>;

public class UpdateScheduleCommandHandler : IRequestHandler<UpdateScheduleCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly ISlotService _slotService;

    public UpdateScheduleCommandHandler(IApplicationDbContext context, ISlotService slotService)
    {
        _context = context;
        _slotService = slotService;
    }

    public async Task<Unit> Handle(UpdateScheduleCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Schedules.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity == null)
            throw new Exception("Schedule not found.");

        // Regenerate slots (DeleteSlotsAsync internally checks for occupied slots)
        await _slotService.DeleteSlotsAsync(entity.BarberId, entity.Date, cancellationToken);
        
        entity.StartTime = request.StartTime;
        entity.EndTime = request.EndTime;

        await _slotService.GenerateSlotsAsync(entity.BarberId, entity.Date, entity.StartTime, entity.EndTime, cancellationToken);
        
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
