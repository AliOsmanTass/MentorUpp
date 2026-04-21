using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly AppDbContext _context;

    public AppointmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Appointment?> GetByIdAsync(Guid id)
        => await _context.Appointments
            .Include(a => a.Mentor).ThenInclude(m => m.User)
            .Include(a => a.Mentee)
            .Include(a => a.Slot)
            .FirstOrDefaultAsync(a => a.Id == id);

    public async Task<IEnumerable<Appointment>> GetAllAsync()
        => await _context.Appointments
            .Include(a => a.Mentor).ThenInclude(m => m.User)
            .Include(a => a.Mentee)
            .Include(a => a.Slot)
            .ToListAsync();

    public async Task<IEnumerable<Appointment>> GetByMentorIdAsync(Guid mentorId)
        => await _context.Appointments
            .Include(a => a.Mentee)
            .Include(a => a.Slot)
            .Where(a => a.MentorId == mentorId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<Appointment>> GetByMenteeIdAsync(Guid menteeId)
        => await _context.Appointments
            .Include(a => a.Mentor).ThenInclude(m => m.User)
            .Include(a => a.Slot)
            .Where(a => a.MenteeId == menteeId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

    public async Task<bool> HasOverlapAsync(
        Guid mentorId,
        Guid menteeId,
        DateTime startTime,
        DateTime endTime)
        => await _context.Appointments.AnyAsync(a =>
            (a.MentorId == mentorId || a.MenteeId == menteeId)
            && a.Status != AppointmentStatus.Cancelled
            && a.Status != AppointmentStatus.Completed
            && a.Slot.StartTime < endTime
            && a.Slot.EndTime > startTime);

    public async Task<IReadOnlyList<Appointment>> GetApprovedPendingRemindersAsync(
        DateTime utcNow,
        TimeSpan reminderLeadTime,
        TimeSpan windowTolerance)
    {
        var windowStart = utcNow.Add(reminderLeadTime).Subtract(windowTolerance);
        var windowEnd = utcNow.Add(reminderLeadTime).Add(windowTolerance);

        var list = await _context.Appointments
            .Include(a => a.Mentor).ThenInclude(m => m.User)
            .Include(a => a.Mentee)
            .Include(a => a.Slot)
            .Where(a => a.Status == AppointmentStatus.Approved
                && !a.ReminderSent
                && a.Slot.StartTime >= windowStart
                && a.Slot.StartTime <= windowEnd)
            .ToListAsync();

        return list;
    }

    public async Task AddAsync(Appointment appointment)
    {
        await _context.Appointments.AddAsync(appointment);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Appointment appointment)
    {
        _context.Appointments.Update(appointment);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment != null)
        {
            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();
        }
    }
}
