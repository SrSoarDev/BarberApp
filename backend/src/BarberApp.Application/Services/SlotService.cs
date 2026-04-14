using BarberApp.Application.Common.Interfaces;
using BarberApp.Application.Common.Interfaces.Persistence;
using BarberApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Services;

public class SlotService : ISlotService
{
    private readonly IApplicationDbContext _context;

    public SlotService(IApplicationDbContext context) => _context = context;

    public async Task GenerateSlotsAsync(int barberId, DateOnly date, TimeOnly startTime, TimeOnly endTime, CancellationToken cancellationToken)
    {
        // 1. Remove existing slots for this barber/date to avoid dupes (if regenerating)
        var existingSlots = await _context.Slots
            .Where(s => s.BarberId == barberId && s.Date == date)
            .ToListAsync(cancellationToken);

        if (existingSlots.Any())
        {
            _context.Slots.RemoveRange(existingSlots);
        }

        // 2. Generate new slots
        var slots = new List<Slot>();
        var current = startTime;

        while (current < endTime)
        {
            slots.Add(new Slot
            {
                BarberId = barberId,
                Date = date,
                StartTime = current,
                IsBlocked = false,
                IsOccupied = false
            });

            // Increment by 15 minutes
            var next = current.AddMinutes(15);
            
            // Safety break for midnight wraparound if ever happens
            if (next <= current && current != startTime) break;
            
            current = next;
        }

        _context.Slots.AddRange(slots);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteSlotsAsync(int barberId, DateOnly date, CancellationToken cancellationToken)
    {
        var slots = await _context.Slots
            .Where(s => s.BarberId == barberId && s.Date == date)
            .ToListAsync(cancellationToken);

        if (slots.Any(s => s.IsOccupied))
        {
            throw new Exception("Cannot delete or modify schedule because there are active appointments in these slots.");
        }

        if (slots.Any())
        {
            _context.Slots.RemoveRange(slots);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task MarkSlotsAsBlockedAsync(int barberId, DateOnly date, TimeOnly startTime, TimeOnly endTime, CancellationToken cancellationToken)
    {
        var slots = await _context.Slots
            .Where(s => s.BarberId == barberId && s.Date == date && s.StartTime >= startTime && s.StartTime < endTime)
            .ToListAsync(cancellationToken);

        if (slots.Any(s => s.IsOccupied))
        {
            throw new Exception("Cannot block time because there are active appointments in this period.");
        }

        foreach (var slot in slots)
        {
            slot.IsBlocked = true;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UnmarkSlotsAsBlockedAsync(int barberId, DateOnly date, TimeOnly startTime, TimeOnly endTime, CancellationToken cancellationToken)
    {
        var slots = await _context.Slots
            .Where(s => s.BarberId == barberId && s.Date == date && s.StartTime >= startTime && s.StartTime < endTime)
            .ToListAsync(cancellationToken);

        foreach (var slot in slots)
        {
            slot.IsBlocked = false;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
