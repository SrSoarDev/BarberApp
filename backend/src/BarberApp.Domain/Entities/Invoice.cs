using BarberApp.Domain.Common;

namespace BarberApp.Domain.Entities;

public class Invoice : AuditableEntity
{
    public int? AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }

    public int BarberId { get; set; }
    public Barber Barber { get; set; } = null!;

    public decimal Amount { get; set; }
}
