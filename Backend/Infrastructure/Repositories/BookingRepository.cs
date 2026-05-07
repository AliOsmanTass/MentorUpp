using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly AppDbContext _context;

    public BookingRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Booking?> GetByIdAsync(Guid id)
        => await _context.Bookings
            .Include(b => b.Mentor).ThenInclude(m => m.User)
            .Include(b => b.Mentee)
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task<IEnumerable<Booking>> GetByMentorIdAsync(Guid mentorId)
        => await _context.Bookings
            .Include(b => b.Mentee)
            .Include(b => b.Mentor).ThenInclude(m => m.User)
            .Where(b => b.MentorId == mentorId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<Booking>> GetByMenteeIdAsync(Guid menteeId)
        => await _context.Bookings
            .Include(b => b.Mentor).ThenInclude(m => m.User)
            .Where(b => b.MenteeId == menteeId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

    public async Task<IReadOnlyList<Booking>> GetApprovedEndedAsync(DateTime utcNow)
        => await _context.Bookings
            .Where(b => b.Status == BookingStatus.Approved && b.EndTime <= utcNow)
            .ToListAsync();

    public async Task<bool> HasOverlapAsync(
        Guid mentorId,
        Guid menteeId,
        DateTime startTime,
        DateTime endTime)
        => await _context.Bookings.AnyAsync(b =>
            (b.MentorId == mentorId || b.MenteeId == menteeId)
            && b.Status != BookingStatus.Rejected
            && b.Status != BookingStatus.Completed
            && b.StartTime < endTime
            && b.EndTime > startTime);

    public async Task<bool> HasApprovedOverlapAsync(
        Guid mentorId,
        Guid menteeId,
        DateTime startTime,
        DateTime endTime)
        => await _context.Bookings.AnyAsync(b =>
            (b.MentorId == mentorId || b.MenteeId == menteeId)
            && b.Status == BookingStatus.Approved
            && b.StartTime < endTime
            && b.EndTime > startTime);

    public async Task<bool> HasApprovedOverlapAsync(
        Guid mentorId,
        Guid menteeId,
        DateTime startTime,
        DateTime endTime,
        Guid excludeBookingId)
        => await _context.Bookings.AnyAsync(b =>
            b.Id != excludeBookingId
            && (b.MentorId == mentorId || b.MenteeId == menteeId)
            && b.Status == BookingStatus.Approved
            && b.StartTime < endTime
            && b.EndTime > startTime);

    public async Task AddAsync(Booking booking)
    {
        await _context.Bookings.AddAsync(booking);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Booking booking)
    {
        _context.Bookings.Update(booking);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking != null)
        {
            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
        }
    }
}
