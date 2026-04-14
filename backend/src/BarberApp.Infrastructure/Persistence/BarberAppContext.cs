using BarberApp.Application.Common.Interfaces.Persistence;
using BarberApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Infrastructure.Persistence;

public class BarberAppContext : DbContext, IApplicationDbContext
{
    public BarberAppContext(DbContextOptions<BarberAppContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Barber> Barbers => Set<Barber>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<BarberService> BarberServices => Set<BarberService>();
    public DbSet<Schedule> Schedules => Set<Schedule>();
    public DbSet<TimeBlock> TimeBlocks => Set<TimeBlock>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Slot> Slots => Set<Slot>();
    public DbSet<AppointmentSlot> AppointmentSlots => Set<AppointmentSlot>();
    public DbSet<WalkInQueue> WalkInQueue => Set<WalkInQueue>();
    public DbSet<Invoice> Invoices => Set<Invoice>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BarberAppContext).Assembly);

        // Global Query Filters for Soft Delete
        modelBuilder.Entity<User>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Barber>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Client>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Service>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<BarberService>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Schedule>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<TimeBlock>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Appointment>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Invoice>().HasQueryFilter(e => e.IsActive);

        base.OnModelCreating(modelBuilder);
    }
}
