using BarberApp.Domain.Common;

namespace BarberApp.Domain.Entities;

public class BarberService : BaseEntity
{
    public int BarberId { get; set; }
    public Barber Barber { get; set; } = null!;

    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;

    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    
    public bool IsActive { get; set; } = true;
}
