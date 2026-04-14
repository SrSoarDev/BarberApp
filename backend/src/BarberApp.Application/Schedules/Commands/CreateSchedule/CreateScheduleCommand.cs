using BarberApp.Application.Common.Interfaces.Persistence;
using BarberApp.Domain.Entities;
using MediatR;

namespace BarberApp.Application.Schedules.Commands.CreateSchedule;

public record CreateScheduleCommand(int BarberId, DateOnly Date, TimeOnly StartTime, TimeOnly EndTime) : IRequest<int>;

public class CreateScheduleCommandHandler : IRequestHandler<CreateScheduleCommand, int>
{
    private readonly IApplicationDbContext _context;
    private readonly BarberApp.Application.Common.Interfaces.ISlotService _slotService;

    public CreateScheduleCommandHandler(IApplicationDbContext context, BarberApp.Application.Common.Interfaces.ISlotService slotService)
    {
        _context = context;
        _slotService = slotService;
    }

    public async Task<int> Handle(CreateScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = new Schedule
        {
            BarberId = request.BarberId,
            Date = request.Date,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            IsActive = true
        };

        _context.Schedules.Add(schedule);
        await _context.SaveChangesAsync(cancellationToken);

        // Auto-generate slots for this schedule
        await _slotService.GenerateSlotsAsync(
            request.BarberId, 
            request.Date, 
            request.StartTime, 
            request.EndTime, 
            cancellationToken);

        return schedule.Id;
    }
}
