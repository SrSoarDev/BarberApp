using BarberApp.Domain.Common;

namespace BarberApp.Domain.Entities;

public class Schedule : BaseEntity
{
    public int BarberId { get; set; }
    public Barber Barber { get; set; } = null!;

    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    
    public bool IsActive { get; set; } = true;
}
