using BarberApp.Domain.Common;

namespace BarberApp.Domain.Entities;

public class Client : AuditableEntity
{
    public int? UserId { get; set; }
    public User? User { get; set; }
    
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    
    public int NoShowCount { get; set; } = 0;
    public bool IsBlocked { get; set; } = false;
}
