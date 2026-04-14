using BarberApp.Domain.Common;

namespace BarberApp.Domain.Entities;

public class Slot : BaseEntity
{
    public int BarberId { get; set; }
    public Barber Barber { get; set; } = null!;

    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }

    public bool IsBlocked { get; set; } = false;
    public bool IsOccupied { get; set; } = false;

    public ICollection<AppointmentSlot> AppointmentSlots { get; set; } = new List<AppointmentSlot>();
}
