using BarberApp.Application.Common.Interfaces.Persistence;
using BarberApp.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Appointments.Commands.RescheduleAppointment;

public record RescheduleAppointmentCommand(int Id, DateTime NewStartDateTime) : IRequest<Unit>;

public class RescheduleAppointmentCommandHandler : IRequestHandler<RescheduleAppointmentCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public RescheduleAppointmentCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(RescheduleAppointmentCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Appointments
            .Include(a => a.AppointmentSlots)
            .ThenInclude(asl => asl.Slot)
            .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

        if (entity == null)
            throw new Exception("Appointment not found.");

        if (!entity.IsActive)
            throw new Exception("Cannot reschedule an inactive appointment.");

        // 1. Get Service details for duration
        var barberService = await _context.BarberServices
            .FirstOrDefaultAsync(bs => bs.BarberId == entity.BarberId && bs.ServiceId == entity.ServiceId, cancellationToken);

        if (barberService == null)
            throw new Exception("Barber no longer provides this service.");

        // 2. Calculate required slots (15m each)
        int slotsNeeded = (int)Math.Ceiling(barberService.DurationMinutes / 15.0);
        
        var newDate = DateOnly.FromDateTime(request.NewStartDateTime);
        var newStartTime = TimeOnly.FromDateTime(request.NewStartDateTime);

        // 3. Fetch potential new slots
        var requestedSlots = await _context.Slots
            .Where(s => s.BarberId == entity.BarberId && s.Date == newDate && s.StartTime >= newStartTime)
            .OrderBy(s => s.StartTime)
            .Take(slotsNeeded)
            .ToListAsync(cancellationToken);

        // 4. Validate new slots
        if (requestedSlots.Count < slotsNeeded)
            throw new Exception("Not enough time slots available for this service at the new time.");

        // Exclude slots that belong to the current appointment being rescheduled
        var currentSlotIds = entity.AppointmentSlots.Select(asl => asl.SlotId).ToList();

        if (requestedSlots.Any(s => (s.IsBlocked || s.IsOccupied) && !currentSlotIds.Contains(s.Id)))
            throw new Exception("One or more required slots are already occupied or blocked.");

        for (int i = 0; i < requestedSlots.Count - 1; i++)
        {
            if (requestedSlots[i].StartTime.AddMinutes(15) != requestedSlots[i+1].StartTime)
                throw new Exception("Requested slots are not consecutive.");
        }

        // 5. Un-occupy old slots
        foreach (var appSlot in entity.AppointmentSlots)
        {
            appSlot.Slot.IsOccupied = false;
        }

        // Remove old link rows
        _context.AppointmentSlots.RemoveRange(entity.AppointmentSlots);

        // 6. Update Appointment
        entity.StartDateTime = request.NewStartDateTime;
        entity.EndDateTime = request.NewStartDateTime.AddMinutes(barberService.DurationMinutes);

        // 7. Occupy new slots and create links
        var newAppointmentSlots = new List<AppointmentSlot>();
        foreach (var slot in requestedSlots)
        {
            slot.IsOccupied = true;
            newAppointmentSlots.Add(new AppointmentSlot
            {
                Appointment = entity,
                Slot = slot
            });
        }
        
        // Ensure EF tracks these new links correctly
        entity.AppointmentSlots = newAppointmentSlots;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
