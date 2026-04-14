using BarberApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Common.Interfaces.Persistence;

public interface IApplicationDbContext
{
    DbSet<Role> Roles { get; }
    DbSet<User> Users { get; }
    DbSet<UserRole> UserRoles { get; }
    DbSet<Barber> Barbers { get; }
    DbSet<Client> Clients { get; }
    DbSet<Service> Services { get; }
    DbSet<BarberService> BarberServices { get; }
    DbSet<Schedule> Schedules { get; }
    DbSet<TimeBlock> TimeBlocks { get; }
    DbSet<Appointment> Appointments { get; }
    DbSet<Slot> Slots { get; }
    DbSet<AppointmentSlot> AppointmentSlots { get; }
    DbSet<WalkInQueue> WalkInQueue { get; }
    DbSet<Invoice> Invoices { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
