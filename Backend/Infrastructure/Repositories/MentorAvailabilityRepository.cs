using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class MentorAvailabilityRepository : IMentorAvailabilityRepository
{
    private readonly AppDbContext _context;

    public MentorAvailabilityRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<MentorAvailability?> GetByIdAsync(Guid id)
        => await _context.Set<MentorAvailability>().FindAsync(id);

    public async Task<IEnumerable<MentorAvailability>> GetByMentorIdAsync(Guid mentorId)
        => await _context.Set<MentorAvailability>()
            .Where(a => a.MentorId == mentorId)
            .OrderBy(a => a.DayOfWeek)
            .ThenBy(a => a.StartTime)
            .ToListAsync();

    public async Task<bool> HasOverlapAsync(
        Guid mentorId,
        DayOfWeek dayOfWeek,
        TimeSpan startTime,
        TimeSpan endTime)
        => await _context.Set<MentorAvailability>().AnyAsync(a =>
            a.MentorId == mentorId
            && a.DayOfWeek == dayOfWeek
            && a.StartTime < endTime
            && a.EndTime > startTime);

    public async Task AddAsync(MentorAvailability availability)
    {
        await _context.Set<MentorAvailability>().AddAsync(availability);
        await _context.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<MentorAvailability> availabilities)
    {
        await _context.Set<MentorAvailability>().AddRangeAsync(availabilities);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var availability = await _context.Set<MentorAvailability>().FindAsync(id);
        if (availability != null)
        {
            _context.Set<MentorAvailability>().Remove(availability);
            await _context.SaveChangesAsync();
        }
    }
}
