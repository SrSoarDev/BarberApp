namespace BarberApp.Domain.Entities;

public class AppointmentSlot
{
    public int AppointmentId { get; set; }
    public Appointment Appointment { get; set; } = null!;

    public int SlotId { get; set; }
    public Slot Slot { get; set; } = null!;
}
