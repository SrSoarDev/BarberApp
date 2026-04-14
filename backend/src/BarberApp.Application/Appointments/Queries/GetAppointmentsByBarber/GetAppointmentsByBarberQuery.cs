using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Appointments.Queries.GetAppointmentsByBarber;

public record AppointmentDto(
    int Id, 
    int ClientId, 
    string ClientName, 
    int ServiceId, 
    string ServiceName, 
    DateTime StartDateTime, 
    DateTime EndDateTime, 
    string Status);

public record GetAppointmentsByBarberQuery(int BarberId, DateOnly Date) : IRequest<List<AppointmentDto>>;

public class GetAppointmentsByBarberQueryHandler : IRequestHandler<GetAppointmentsByBarberQuery, List<AppointmentDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAppointmentsByBarberQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<AppointmentDto>> Handle(GetAppointmentsByBarberQuery request, CancellationToken cancellationToken)
    {
        var startOfDay = request.Date.ToDateTime(TimeOnly.MinValue);
        var endOfDay = request.Date.ToDateTime(TimeOnly.MaxValue);

        return await _context.Appointments
            .AsNoTracking()
            .Where(a => a.BarberId == request.BarberId && 
                        a.StartDateTime >= startOfDay && 
                        a.StartDateTime <= endOfDay)
            .Include(a => a.Client)
            .Include(a => a.Service)
            .Select(a => new AppointmentDto(
                a.Id,
                a.ClientId,
                a.Client.Name,
                a.ServiceId,
                a.Service.Name,
                a.StartDateTime,
                a.EndDateTime,
                a.Status))
            .ToListAsync(cancellationToken);
    }
}
