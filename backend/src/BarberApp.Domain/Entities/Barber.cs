using BarberApp.Domain.Common;

namespace BarberApp.Domain.Entities;

public class Barber : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    
    public bool IsActive { get; set; } = true;

    public ICollection<BarberService> BarberServices { get; set; } = new List<BarberService>();
    public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    public ICollection<TimeBlock> TimeBlocks { get; set; } = new List<TimeBlock>();
}
