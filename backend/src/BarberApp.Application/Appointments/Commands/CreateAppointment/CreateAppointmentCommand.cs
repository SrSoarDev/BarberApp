using BarberApp.Application.Common.Interfaces.Persistence;
using BarberApp.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Appointments.Commands.CreateAppointment;

public record CreateAppointmentCommand(int BarberId, int ClientId, int ServiceId, DateTime StartDateTime) : IRequest<int>;

public class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateAppointmentCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<int> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
    {
        // 1. Get Service details to know duration
        var barberService = await _context.BarberServices
            .FirstOrDefaultAsync(bs => bs.BarberId == request.BarberId && bs.ServiceId == request.ServiceId, cancellationToken);

        if (barberService == null)
            throw new Exception("Barber does not provide this service.");

        // 2. Calculate required slots (15m each)
        int slotsNeeded = (int)Math.Ceiling(barberService.DurationMinutes / 15.0);
        
        var date = DateOnly.FromDateTime(request.StartDateTime);
        var startTime = TimeOnly.FromDateTime(request.StartDateTime);

        // 3. Fetch potential slots
        var requestedSlots = await _context.Slots
            .Where(s => s.BarberId == request.BarberId && s.Date == date && s.StartTime >= startTime)
            .OrderBy(s => s.StartTime)
            .Take(slotsNeeded)
            .ToListAsync(cancellationToken);

        // 4. Validate slots
        if (requestedSlots.Count < slotsNeeded)
            throw new Exception("Not enough time slots available for this service.");

        if (requestedSlots.Any(s => s.IsBlocked || s.IsOccupied))
            throw new Exception("One or more required slots are already occupied or blocked.");
            
        // Validate continuity (no gaps)
        for (int i = 0; i < requestedSlots.Count - 1; i++)
        {
            if (requestedSlots[i].StartTime.AddMinutes(15) != requestedSlots[i+1].StartTime)
                throw new Exception("Requested slots are not consecutive.");
        }

        // 5. Create Appointment
        var appointment = new Appointment
        {
            BarberId = request.BarberId,
            ClientId = request.ClientId,
            ServiceId = request.ServiceId,
            StartDateTime = request.StartDateTime,
            EndDateTime = request.StartDateTime.AddMinutes(barberService.DurationMinutes),
            Status = "Scheduled",
            IsActive = true
        };

        _context.Appointments.Add(appointment);
        
        // 6. Occupy slots and create link
        foreach (var slot in requestedSlots)
        {
            slot.IsOccupied = true;
            _context.AppointmentSlots.Add(new AppointmentSlot
            {
                Appointment = appointment,
                Slot = slot
            });
        }

        await _context.SaveChangesAsync(cancellationToken);

        return appointment.Id;
    }
}
