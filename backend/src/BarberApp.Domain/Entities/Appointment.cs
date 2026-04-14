using BarberApp.Domain.Common;

namespace BarberApp.Domain.Entities;

public class Appointment : AuditableEntity
{
    public int BarberId { get; set; }
    public Barber Barber { get; set; } = null!;

    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;

    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }

    public string Status { get; set; } = "Scheduled"; // Scheduled, Completed, Cancelled, NoShow
    public int RescheduleCount { get; set; } = 0;

    public ICollection<AppointmentSlot> AppointmentSlots { get; set; } = new List<AppointmentSlot>();
}
