using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class SlotRepository : ISlotRepository
{
    private readonly AppDbContext _context;

    public SlotRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<MentorSlot?> GetByIdAsync(Guid id)
        => await _context.Slots.FindAsync(id);

    public async Task<IEnumerable<MentorSlot>> GetAllAsync()
        => await _context.Slots
            .Include(s => s.Mentor).ThenInclude(m => m.User)
            .ToListAsync();

    public async Task<IEnumerable<MentorSlot>> GetByMentorIdAsync(Guid mentorId)
        => await _context.Slots
            .Where(s => s.MentorId == mentorId)
            .OrderBy(s => s.StartTime)
            .ToListAsync();

    public async Task<IEnumerable<MentorSlot>> GetAvailableByMentorAndRangeAsync(
        Guid mentorId,
        DateTime startFrom,
        DateTime endTo)
        => await _context.Slots
            .Where(s => s.MentorId == mentorId
                && s.Status == SlotStatus.Available
                && s.StartTime >= startFrom
                && s.EndTime <= endTo)
            .OrderBy(s => s.StartTime)
            .ToListAsync();

    public async Task<MentorSlot?> GetByMentorAndTimeAsync(
        Guid mentorId,
        DateTime startTime,
        DateTime endTime)
        => await _context.Slots
            .Where(s => s.MentorId == mentorId
                && s.StartTime == startTime
                && s.EndTime == endTime)
            .FirstOrDefaultAsync();

    public async Task<MentorSlot?> GetAvailableSlotForMentorAsync(
        Guid mentorId,
        DateTime startTime,
        DateTime endTime)
        => await _context.Slots
            .Where(s => s.MentorId == mentorId
                && s.Status == SlotStatus.Available
                && s.StartTime == startTime
                && s.EndTime == endTime)
            .FirstOrDefaultAsync();

    public async Task<bool> HasSlotAsync(Guid mentorId, DateTime startTime, DateTime endTime)
        => await _context.Slots.AnyAsync(s =>
            s.MentorId == mentorId
            && s.StartTime == startTime
            && s.EndTime == endTime);

    public async Task AddAsync(MentorSlot slot)
    {
        await _context.Slots.AddAsync(slot);
        await _context.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<MentorSlot> slots)
    {
        await _context.Slots.AddRangeAsync(slots);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(MentorSlot slot)
    {
        _context.Slots.Update(slot);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var slot = await _context.Slots.FindAsync(id);
        if (slot != null)
        {
            _context.Slots.Remove(slot);
            await _context.SaveChangesAsync();
        }
    }
}
