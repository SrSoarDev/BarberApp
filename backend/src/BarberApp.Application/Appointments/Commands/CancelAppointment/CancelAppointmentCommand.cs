using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Appointments.Commands.CancelAppointment;

public record CancelAppointmentCommand(int Id) : IRequest<Unit>;

public class CancelAppointmentCommandHandler : IRequestHandler<CancelAppointmentCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public CancelAppointmentCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Appointments
            .Include(a => a.AppointmentSlots)
            .ThenInclude(asl => asl.Slot)
            .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

        if (entity == null)
            throw new Exception("Appointment not found.");

        // Free slots
        foreach (var appSlot in entity.AppointmentSlots)
        {
            appSlot.Slot.IsOccupied = false;
        }

        // Soft delete appointment
        entity.IsActive = false;
        entity.Status = "Cancelled";

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
