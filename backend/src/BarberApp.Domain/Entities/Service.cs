using BarberApp.Domain.Common;

namespace BarberApp.Domain.Entities;

public class Service : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<BarberService> BarberServices { get; set; } = new List<BarberService>();
}
