using BarberApp.Domain.Common;

namespace BarberApp.Domain.Entities;

public class WalkInQueue : BaseEntity
{
    public int BarberId { get; set; }
    public Barber Barber { get; set; } = null!;

    public string ClientName { get; set; } = string.Empty;
    public string? ClientPhone { get; set; }

    public DateTime ArrivalTime { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Waiting"; // Waiting, Serving, Completed, Cancelled
}
